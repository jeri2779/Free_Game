using UnityEngine;

namespace Player
{
    // 지면 보정 전의 실제 수평 속도, 다음 이동에 쓸 수직 속도, 이미 쓴 점프 입력 시각입니다.
    public readonly struct MotionResult
    {
        public Vector3 ActualWalk { get; }
        public float WalkSpeed { get; }
        public float VerticalSpeed { get; }
        public bool IsGroundMove { get; }
        public bool IsSprinting { get; }
        public double? UsedJump { get; }
        public bool IsWalking => ActualWalk != Vector3.zero;

        public MotionResult(Vector3 actualWalk, float verticalSpeed, bool isSprinting, double? usedJump, bool isGroundMove)
        {
            ActualWalk = actualWalk;
            WalkSpeed = actualWalk.magnitude;
            VerticalSpeed = verticalSpeed;
            IsSprinting = isSprinting;
            UsedJump = usedJump;
            IsGroundMove = isGroundMove;
        }
    }
}
