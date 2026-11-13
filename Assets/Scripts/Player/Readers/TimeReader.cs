using UnityEngine;

namespace Player
{
    // 물리 박자 간격과 박자 시각, 지금 화면 시각을 읽어 알려주는 읽기 클래스
    public class TimeReader
    {
        // 물리 박자 한 번의 간격(초)을 돌려준다
        public float ReadDeltaTime()
        {
            return Time.fixedDeltaTime;
        }

        // 마지막 물리 박자가 시작된 시각(초)을 돌려준다
        public double ReadFixedTime()
        {
            return Time.fixedTimeAsDouble;
        }

        // 지금 화면이 시작된 시각(초)을 돌려준다
        public double ReadFrameTime()
        {
            return Time.timeAsDouble;
        }
    }
}
