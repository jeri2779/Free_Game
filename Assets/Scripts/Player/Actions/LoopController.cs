using UnityEngine.LowLevel;

namespace Player
{
    // 이동 처리와 카메라 보간 처리를 Unity 실행 순서에 끼우거나 빼서 켜고 끄는 적용 클래스 (서 있을 때는 우리 코드가 실행 순서에 없음)
    public class LoopController
    {
        private readonly LoopReader loopReader;
        private readonly LoopCalc loopCalc;

        // 지금 실행 순서를 읽을 담당과 새 실행 순서를 계산할 담당을 받아 둔다
        public LoopController(LoopReader loopReader, LoopCalc loopCalc)
        {
            this.loopReader = loopReader;
            this.loopCalc = loopCalc;
        }

        // 이동 처리와 카메라 보간 처리를 실행 순서에 넣는다 (이미 들어 있으면 뺀 뒤 다시 넣어 겹치지 않고, 바꾼 순서는 다음 화면부터 쓰인다)
        public void StartLoops()
        {
            PlayerLoopSystem currentLoop = loopReader.ReadLoop();
            PlayerLoopSystem activeLoop = loopCalc.GetTickLoop(currentLoop);
            PlayerLoop.SetPlayerLoop(activeLoop);
        }

        // 이동 처리와 카메라 보간 처리를 실행 순서에서 뺀다 (바꾼 순서는 다음 화면부터 쓰인다)
        public void StopLoops()
        {
            PlayerLoopSystem currentLoop = loopReader.ReadLoop();
            PlayerLoopSystem idleLoop = loopCalc.GetIdleLoop(currentLoop);
            PlayerLoop.SetPlayerLoop(idleLoop);
        }

        public void UseFrameLoop()
        {
            PlayerLoopSystem currentLoop = loopReader.ReadLoop();
            PlayerLoopSystem frameLoop = loopCalc.GetFrameLoop(currentLoop);
            PlayerLoop.SetPlayerLoop(frameLoop);
        }
    }
}
