using UnityEngine;

namespace Player
{
    // 계산된 속도·재생 배율·점프·땅·공중 값을 캐릭터 모델의 애니메이터 파라미터에 적용하는 적용 클래스
    public class MotionAnimator
    {
        // 애니메이터 컨트롤러가 그림 섞기 속도에 붙인 이름
        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        // 애니메이터 컨트롤러가 그림 재생 배율에 붙인 이름
        private static readonly int MotionSpeedHash = Animator.StringToHash("MotionSpeed");

        // 애니메이터 컨트롤러가 점프 시작에 붙인 이름
        private static readonly int JumpHash = Animator.StringToHash("Jump");

        // 애니메이터 컨트롤러가 땅 닿음에 붙인 이름
        private static readonly int GroundedHash = Animator.StringToHash("Grounded");

        // 애니메이터 컨트롤러가 공중 떨어짐에 붙인 이름
        private static readonly int FreeFallHash = Animator.StringToHash("FreeFall");

        private readonly Animator bodyAnimator;

        private readonly AnimSettings animSettings;
        private double lastGroundTime;

        public MotionAnimator(Animator bodyAnimator, AnimSettings animSettings)
        {
            this.bodyAnimator = bodyAnimator;
            this.animSettings = animSettings;
        }

        public void EnableAnimation()
        {
            bodyAnimator.fireEvents = false;
        }

        public void StopWalking()
        {
            bodyAnimator.SetFloat(SpeedHash, 0f);
        }

        public void UpdateAnimation(MotionResult motionResult, MoveStep moveStep)
        {
            bool wasGrounded = moveStep.WasGrounded;
            double currentTime = moveStep.CurrentTime;
            if (wasGrounded)
            {
                lastGroundTime = currentTime;
            }

            float moveSpeed = motionResult.WalkSpeed;
            float playRate = Mathf.Max(animSettings.FootRateCurve.Evaluate(moveSpeed),
                moveSpeed / animSettings.RunClipSpeed);
            bool isRising = motionResult.VerticalSpeed > 0f;
            bool isFreeFall = currentTime - lastGroundTime > animSettings.FallDelay;
            ApplyAnimation(moveSpeed, playRate, isRising, wasGrounded, isFreeFall);
        }

        private void ApplyAnimation(float moveSpeed, float playRate, bool isRising, bool isGrounded, bool isFreeFall)
        {
            bodyAnimator.SetFloat(SpeedHash, moveSpeed);
            bodyAnimator.SetFloat(MotionSpeedHash, playRate);
            bodyAnimator.SetBool(JumpHash, isRising);
            bodyAnimator.SetBool(GroundedHash, isGrounded);
            bodyAnimator.SetBool(FreeFallHash, isFreeFall);
        }
    }
}
