using UnityEngine.LowLevel;

namespace Player
{
    // 비활성 상태에서는 입력이나 이전 프레임의 콜백이 실행을 재개할 수 없습니다.
    public sealed class LoopController
    {
        private enum LoopPhase
        {
            Disabled,
            Idle,
            Moving,
            Blending
        }

        private readonly LoopCalc loopCalc;
        private LoopPhase currentPhase = LoopPhase.Disabled;

        public LoopController(PlayerLoopSystem.UpdateFunction tickHandler, PlayerLoopSystem.UpdateFunction frameHandler)
        {
            loopCalc = new LoopCalc(tickHandler, frameHandler);
        }

        public void EnableLoop()
        {
            currentPhase = LoopPhase.Idle;
            StartLoops();
        }

        public void DisableLoop()
        {
            RemoveLoops();
            currentPhase = LoopPhase.Disabled;
        }

        public void StartLoops()
        {
            if (currentPhase != LoopPhase.Idle && currentPhase != LoopPhase.Blending)
            {
                return;
            }

            PlayerLoop.SetPlayerLoop(loopCalc.GetTickLoop(PlayerLoop.GetCurrentPlayerLoop()));
            currentPhase = LoopPhase.Moving;
        }

        public void FinishTick(bool shouldRunMove)
        {
            if (currentPhase == LoopPhase.Moving && !shouldRunMove)
            {
                PlayerLoop.SetPlayerLoop(loopCalc.GetFrameLoop(PlayerLoop.GetCurrentPlayerLoop()));
                currentPhase = LoopPhase.Blending;
            }
        }

        public void FinishFrame(bool isBlendDone)
        {
            if (currentPhase == LoopPhase.Blending && isBlendDone)
            {
                RemoveLoops();
                currentPhase = LoopPhase.Idle;
            }
        }

        private void RemoveLoops()
        {
            if (currentPhase == LoopPhase.Moving || currentPhase == LoopPhase.Blending)
            {
                PlayerLoop.SetPlayerLoop(loopCalc.GetIdleLoop(PlayerLoop.GetCurrentPlayerLoop()));
            }
        }
    }
}
