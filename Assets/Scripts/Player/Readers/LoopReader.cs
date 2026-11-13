using UnityEngine.LowLevel;

namespace Player
{
    // 지금 Unity 실행 순서(PlayerLoop)를 읽어 알려주는 읽기 클래스
    public class LoopReader
    {
        // 지금 쓰이는 Unity 실행 순서를 돌려준다 (돌려받은 값은 복사본이라 고쳐도 엔진에 바로 반영되지 않는다)
        public PlayerLoopSystem ReadLoop()
        {
            return PlayerLoop.GetCurrentPlayerLoop();
        }
    }
}
