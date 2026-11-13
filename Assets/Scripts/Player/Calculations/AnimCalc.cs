using UnityEngine;

namespace Player
{
    // 실제 이동 속도·떨어짐 속도·땅 닿음 시각으로 애니메이터에 넣을 값을 계산하는 계산 클래스
    public class AnimCalc
    {
        private readonly AnimSettings animSettings;

        // 애니메이션 연결 설정을 받아 둔다
        public AnimCalc(AnimSettings animSettings)
        {
            this.animSettings = animSettings;
        }

        // 실제로 움직인 걷기 속도의 크기를 그림 섞기 속도로 계산한다
        public float GetBlendSpeed(Vector3 actualWalk)
        {
            return actualWalk.magnitude;
        }

        // 측정한 발 맞춤 배율과, 달리기 그림 기준 속도보다 빠를 때의 배율 중 큰 값을 재생 배율로 계산한다 (발 미끄러짐 방지)
        public float GetMotionScale(float blendSpeed)
        {
            return Mathf.Max(animSettings.FootRateCurve.Evaluate(blendSpeed), blendSpeed / animSettings.RunClipSpeed);
        }

        // 떨어짐 속도가 위쪽이면 점프로 올라가는 중이라고 판단한다
        public bool CheckRising(float fallVelocity)
        {
            return fallVelocity > 0f;
        }

        // 땅에 닿아 있으면 지금 시각을, 아니면 보관된 마지막 땅 닿음 시각을 계산한다
        public double GetGroundTime(bool isGrounded, double currentTime, double lastGroundTime)
        {
            return isGrounded ? currentTime : lastGroundTime;
        }

        // 마지막 땅 닿음 시각에서 공중 그림 대기 시간보다 오래 지났으면 공중이라고 판단한다
        public bool CheckFreeFall(double currentTime, double groundTime)
        {
            return currentTime - groundTime > animSettings.FallDelay;
        }
    }
}
