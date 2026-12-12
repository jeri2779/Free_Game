using UnityEngine.LowLevel;

namespace Player
{
    // 이동이 끝나면 마지막 자세까지 보간한 뒤 두 콜백을 모두 해제합니다.
    public sealed class LoopController
    {
        private readonly LoopCalc loopCalc;
        private bool isRunning;
        private bool isBlending;

        public LoopController(PlayerLoopSystem.UpdateFunction tickHandler, PlayerLoopSystem.UpdateFunction frameHandler)
        {
            loopCalc = new LoopCalc(tickHandler, frameHandler);
        }

        public void StartLoops()
        {
            if (isRunning)
            {
                return;
            }

            PlayerLoop.SetPlayerLoop(loopCalc.GetTickLoop(PlayerLoop.GetCurrentPlayerLoop()));
            isRunning = true;
            isBlending = false;
        }

        public void FinishTick(bool shouldRunMove)
        {
            if (isRunning && !shouldRunMove)
            {
                PlayerLoop.SetPlayerLoop(loopCalc.GetFrameLoop(PlayerLoop.GetCurrentPlayerLoop()));
                isRunning = false;
                isBlending = true;
            }
        }

        public void FinishFrame(bool isBlendDone)
        {
            if (isBlending && isBlendDone)
            {
                StopLoops();
            }
        }

        public void StopLoops()
        {
            PlayerLoop.SetPlayerLoop(loopCalc.GetIdleLoop(PlayerLoop.GetCurrentPlayerLoop()));
            isRunning = false;
            isBlending = false;
        }
    }
}
