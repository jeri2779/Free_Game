using UnityEngine.LowLevel;

namespace Player
{
    // 이동 박자 신호와 화면 신호를 Unity 실행 순서에 끼우거나 빼서 켜고 끄는 적용 클래스 (서 있을 때는 우리 코드가 실행 순서에 없음)
    public class BeatApplier
    {
        private readonly LoopReader loopReader;
        private readonly LoopCalc loopCalc;

        // 지금 실행 순서를 읽을 담당과 새 실행 순서를 계산할 담당을 받아 둔다
        public BeatApplier(LoopReader loopReader, LoopCalc loopCalc)
        {
            this.loopReader = loopReader;
            this.loopCalc = loopCalc;
        }

        // 박자·화면 신호를 실행 순서에 넣는다 (이미 들어 있으면 뺀 뒤 다시 넣어 겹치지 않고, 바꾼 순서는 다음 화면부터 쓰인다)
        public void StartBeat()
        {
            PlayerLoop.SetPlayerLoop(loopCalc.GetBeatLoop(loopReader.ReadLoop()));
        }

        // 박자 신호를 계속 받는다 (실행 순서를 그대로 둔다)
        public void KeepBeat()
        {
        }

        // 박자·화면 신호를 실행 순서에서 뺀다 (바꾼 순서는 다음 화면부터 쓰인다)
        public void StopBeat()
        {
            PlayerLoop.SetPlayerLoop(loopCalc.GetIdleLoop(loopReader.ReadLoop()));
        }
    }
}
