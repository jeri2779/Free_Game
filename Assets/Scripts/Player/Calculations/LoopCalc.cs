using System;
using System.Collections.Generic;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Player
{
    // 이동 처리와 카메라 보간 처리를 Unity 실행 순서에 넣거나 뺀 새 실행 순서를 계산하는 계산 클래스
    public class LoopCalc
    {
        // 이동 처리를 Input System의 FixedUpdate 입력 처리 바로 뒤(예전 FixedUpdate 알림과 같은 자리)에 넣기 위한 칸 차이
        private const int AfterSlot = 1;
        private readonly PlayerLoopSystem tickSystem;
        private readonly PlayerLoopSystem frameSystem;

        // FixedUpdate 턴 함수와 화면 턴 함수를 실행 순서에 넣을 항목으로 한 번만 만들어 둔다
        public LoopCalc(PlayerLoopSystem.UpdateFunction tickHandler, PlayerLoopSystem.UpdateFunction frameHandler)
        {
            tickSystem = new PlayerLoopSystem { type = typeof(TickSystem), updateDelegate = tickHandler };
            frameSystem = new PlayerLoopSystem { type = typeof(FrameSystem), updateDelegate = frameHandler };
        }

        // 우리가 넣은 처리를 모두 뺀 뒤 이동 처리는 FixedUpdate 입력 처리 바로 뒤에, 카메라 보간 처리는 LateUpdate 바로 앞에 넣은 실행 순서를 계산한다
        public PlayerLoopSystem GetTickLoop(PlayerLoopSystem currentLoop)
        {
            return GetPhaseLoop(currentLoop, InsertTick, InsertFrame);
        }

        // 우리가 넣은 처리를 모두 뺀 실행 순서를 계산한다 (서 있을 때 우리 코드가 한 번도 불리지 않게 함)
        public PlayerLoopSystem GetIdleLoop(PlayerLoopSystem currentLoop)
        {
            return GetPhaseLoop(currentLoop, RemoveOwn, RemoveOwn);
        }

        // 이동 계산을 멈추고 마지막 위치까지 화면 보간만 진행합니다.
        public PlayerLoopSystem GetFrameLoop(PlayerLoopSystem currentLoop)
        {
            return GetPhaseLoop(currentLoop, RemoveOwn, InsertFrame);
        }

        // 원본을 건드리지 않도록 단계 목록을 복사한 뒤, FixedUpdate 단계와 LateUpdate 앞 단계에 각각 고칠 방법을 적용한 실행 순서를 계산한다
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

        // 우리가 넣은 처리를 뺀 뒤 Input System의 FixedUpdate 입력 처리 바로 뒤에 이동 처리를 넣은 목록을 계산한다
        private PlayerLoopSystem[] InsertTick(PlayerLoopSystem[] phaseSteps)
        {
            PlayerLoopSystem[] cleanSteps = RemoveOwn(phaseSteps);
            int inputSlot = Array.FindIndex(cleanSteps, step => step.type == typeof(FixedUpdate.NewInputFixedUpdate));
            return InsertSystem(cleanSteps, inputSlot + AfterSlot, tickSystem);
        }

        // 우리가 넣은 처리를 뺀 뒤 스크립트 LateUpdate(Cinemachine이 카메라를 옮기는 곳) 바로 앞에 카메라 보간 처리를 넣은 목록을 계산한다
        private PlayerLoopSystem[] InsertFrame(PlayerLoopSystem[] phaseSteps)
        {
            PlayerLoopSystem[] cleanSteps = RemoveOwn(phaseSteps);
            int lateSlot = Array.FindIndex(cleanSteps, step => step.type == typeof(PreLateUpdate.ScriptRunBehaviourLateUpdate));
            return InsertSystem(cleanSteps, lateSlot, frameSystem);
        }

        // 이동 처리와 카메라 보간 처리를 뺀 목록을 계산한다 (이미 들어 있어도 겹쳐 넣지 않게 함)
        private PlayerLoopSystem[] RemoveOwn(PlayerLoopSystem[] phaseSteps)
        {
            return Array.FindAll(phaseSteps, step => step.type != typeof(TickSystem) && step.type != typeof(FrameSystem));
        }

        // 목록의 정해진 자리에 항목 하나를 넣은 새 목록을 계산한다
        private PlayerLoopSystem[] InsertSystem(PlayerLoopSystem[] phaseSteps, int insertSlot, PlayerLoopSystem addedSystem)
        {
            var insertedSteps = new List<PlayerLoopSystem>(phaseSteps);
            insertedSteps.Insert(insertSlot, addedSystem);
            return insertedSteps.ToArray();
        }

        // 실행 순서 안에서 이동 처리를 알아보는 표시
        private struct TickSystem
        {
        }

        // 실행 순서 안에서 카메라 보간 처리를 알아보는 표시
        private struct FrameSystem
        {
        }
    }
}
