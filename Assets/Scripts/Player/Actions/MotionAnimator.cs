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

        // 파라미터를 넣을 캐릭터 모델의 애니메이터를 받아 둔다
        public MotionAnimator(Animator bodyAnimator)
        {
            this.bodyAnimator = bodyAnimator;
        }

        // 발소리·착지 이벤트를 받을 곳이 없으니 그림 속 이벤트 호출을 끈다
        public void ApplySetup()
        {
            bodyAnimator.fireEvents = false;
        }

        // 계산된 값들을 애니메이터 파라미터에 넣는다
        public void ApplyAnimation(float moveSpeed, float playRate, bool isRising, bool isGrounded, bool isFreeFall)
        {
            bodyAnimator.SetFloat(SpeedHash, moveSpeed);
            bodyAnimator.SetFloat(MotionSpeedHash, playRate);
            bodyAnimator.SetBool(JumpHash, isRising);
            bodyAnimator.SetBool(GroundedHash, isGrounded);
            bodyAnimator.SetBool(FreeFallHash, isFreeFall);
        }
    }
}
