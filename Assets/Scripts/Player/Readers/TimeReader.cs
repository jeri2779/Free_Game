using UnityEngine;

namespace Player
{
    // FixedUpdate 간격과 FixedUpdate 시각, 지금 화면 시각을 읽어 알려주는 읽기 클래스
    public class TimeReader
    {
        // FixedUpdate 한 번의 간격(초)을 돌려준다
        public float ReadFixedStep()
        {
            return Time.fixedDeltaTime;
        }

        // 마지막 FixedUpdate가 시작된 시각(초)을 돌려준다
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
