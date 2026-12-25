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
        private readonly PlayerLoopSystem.UpdateFunction tickHandler;
        private readonly PlayerLoopSystem.UpdateFunction frameHandler;
        private LoopPhase currentPhase = LoopPhase.Disabled;

        public LoopController(PlayerLoopSystem.UpdateFunction tickHandler, PlayerLoopSystem.UpdateFunction frameHandler)
        {
            this.tickHandler = tickHandler;
            this.frameHandler = frameHandler;
            loopCalc = new LoopCalc(RunTick, RunFrame);
        }

        private void RunTick()
        {
            RunActive(tickHandler);
        }

        private void RunFrame()
        {
            RunActive(frameHandler);
        }

        // 꺼져 있는지는 여기서만 확인합니다.
        private void RunActive(PlayerLoopSystem.UpdateFunction loopHandler)
        {
            if (currentPhase == LoopPhase.Disabled)
            {
                return;
            }

            loopHandler();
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
