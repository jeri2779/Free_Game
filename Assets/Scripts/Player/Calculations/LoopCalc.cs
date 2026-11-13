using System;
using System.Collections.Generic;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Player
{
    // 이동 박자 신호와 화면 신호를 Unity 실행 순서에 넣거나 뺀 새 실행 순서를 계산하는 계산 클래스
    public class LoopCalc
    {
        // 박자 신호를 Input System 고정 박자 처리 바로 뒤(예전 박자 알림과 같은 자리)에 넣기 위한 칸 차이
        private const int AfterSlot = 1;
        private readonly PlayerLoopSystem tickSystem;
        private readonly PlayerLoopSystem frameSystem;

        // 이동 박자 턴 함수와 화면 턴 함수를 실행 순서에 넣을 신호로 한 번만 만들어 둔다
        public LoopCalc(PlayerLoopSystem.UpdateFunction tickHandler, PlayerLoopSystem.UpdateFunction frameHandler)
        {
            tickSystem = new PlayerLoopSystem { type = typeof(TickSystem), updateDelegate = tickHandler };
            frameSystem = new PlayerLoopSystem { type = typeof(FrameSystem), updateDelegate = frameHandler };
        }

        // 우리 신호를 모두 뺀 뒤 박자 신호는 고정 박자 입력 처리 바로 뒤에, 화면 신호는 LateUpdate 바로 앞에 넣은 실행 순서를 계산한다
        public PlayerLoopSystem GetBeatLoop(PlayerLoopSystem currentLoop)
        {
            return GetPhaseLoop(currentLoop, InsertTick, InsertFrame);
        }

        // 우리 신호를 모두 뺀 실행 순서를 계산한다 (서 있을 때 우리 코드가 한 번도 불리지 않게 함)
        public PlayerLoopSystem GetIdleLoop(PlayerLoopSystem currentLoop)
        {
            return GetPhaseLoop(currentLoop, RemoveOwn, RemoveOwn);
        }

        // 원본을 건드리지 않도록 단계 목록을 복사한 뒤, 고정 박자 단계와 LateUpdate 앞 단계에 각각 고칠 방법을 적용한 실행 순서를 계산한다
        private PlayerLoopSystem GetPhaseLoop(PlayerLoopSystem currentLoop, Func<PlayerLoopSystem[], PlayerLoopSystem[]> tickEdit, Func<PlayerLoopSystem[], PlayerLoopSystem[]> frameEdit)
        {
            PlayerLoopSystem[] phaseSystems = (PlayerLoopSystem[])currentLoop.subSystemList.Clone();
            int tickPhase = Array.FindIndex(phaseSystems, phase => phase.type == typeof(FixedUpdate));
            int framePhase = Array.FindIndex(phaseSystems, phase => phase.type == typeof(PreLateUpdate));
            phaseSystems[tickPhase].subSystemList = tickEdit(phaseSystems[tickPhase].subSystemList);
            phaseSystems[framePhase].subSystemList = frameEdit(phaseSystems[framePhase].subSystemList);
            PlayerLoopSystem editedLoop = currentLoop;
            editedLoop.subSystemList = phaseSystems;
            return editedLoop;
        }

        // 우리 신호를 뺀 뒤 Input System 고정 박자 처리 바로 뒤에 박자 신호를 넣은 목록을 계산한다
        private PlayerLoopSystem[] InsertTick(PlayerLoopSystem[] phaseSteps)
        {
            PlayerLoopSystem[] cleanSteps = RemoveOwn(phaseSteps);
            int inputSlot = Array.FindIndex(cleanSteps, step => step.type == typeof(FixedUpdate.NewInputFixedUpdate));
            return InsertSystem(cleanSteps, inputSlot + AfterSlot, tickSystem);
        }

        // 우리 신호를 뺀 뒤 스크립트 LateUpdate(Cinemachine이 카메라를 옮기는 곳) 바로 앞에 화면 신호를 넣은 목록을 계산한다
        private PlayerLoopSystem[] InsertFrame(PlayerLoopSystem[] phaseSteps)
        {
            PlayerLoopSystem[] cleanSteps = RemoveOwn(phaseSteps);
            int lateSlot = Array.FindIndex(cleanSteps, step => step.type == typeof(PreLateUpdate.ScriptRunBehaviourLateUpdate));
            return InsertSystem(cleanSteps, lateSlot, frameSystem);
        }

        // 박자 신호와 화면 신호를 뺀 목록을 계산한다 (이미 들어 있어도 겹쳐 넣지 않게 함)
        private PlayerLoopSystem[] RemoveOwn(PlayerLoopSystem[] phaseSteps)
        {
            return Array.FindAll(phaseSteps, step => step.type != typeof(TickSystem) && step.type != typeof(FrameSystem));
        }

        // 목록의 정해진 자리에 신호 하나를 넣은 새 목록을 계산한다
        private PlayerLoopSystem[] InsertSystem(PlayerLoopSystem[] phaseSteps, int insertSlot, PlayerLoopSystem addedSystem)
        {
            var insertedSteps = new List<PlayerLoopSystem>(phaseSteps);
            insertedSteps.Insert(insertSlot, addedSystem);
            return insertedSteps.ToArray();
        }

        // 실행 순서 안에서 이동 박자 신호를 알아보는 표시
        private struct TickSystem
        {
        }

        // 실행 순서 안에서 화면 신호를 알아보는 표시
        private struct FrameSystem
        {
        }
    }
}
