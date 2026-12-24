using UnityEngine;

namespace Player
{
    // 한 번의 이동 계산에서 읽는 입력입니다. 점프 입력은 사용한 뒤에만 지웁니다.
    public readonly struct InputState
    {
        public Vector2 MoveInput { get; }
        public bool IsSprintHeld { get; }
        public bool IsCrouchHeld { get; }
        public double? JumpTime { get; }
        public float LookYaw { get; }
        public bool IsFirstView { get; }

        internal InputState(Vector2 moveInput, bool sprintHeld, bool crouchHeld, double? jumpTime)
            : this(moveInput, sprintHeld, crouchHeld, jumpTime, 0f, false)
        {
        }

        private InputState(Vector2 moveInput, bool sprintHeld, bool crouchHeld, double? jumpTime,
            float lookYaw, bool isFirstView)
        {
            MoveInput = moveInput;
            IsSprintHeld = sprintHeld;
            IsCrouchHeld = crouchHeld;
            JumpTime = jumpTime;
            LookYaw = lookYaw;
            IsFirstView = isFirstView;
        }

        internal InputState WithMove(Vector2 moveInput) =>
            new InputState(moveInput, IsSprintHeld, IsCrouchHeld, JumpTime, LookYaw, IsFirstView);

        internal InputState WithSprint(bool isHeld) =>
            new InputState(MoveInput, isHeld, IsCrouchHeld, JumpTime, LookYaw, IsFirstView);

        internal InputState WithCrouch(bool isHeld) =>
            new InputState(MoveInput, IsSprintHeld, isHeld, JumpTime, LookYaw, IsFirstView);

        internal InputState WithJump(double? jumpTime) =>
            new InputState(MoveInput, IsSprintHeld, IsCrouchHeld, jumpTime, LookYaw, IsFirstView);

        internal InputState WithLook(float lookYaw, bool isFirstView) =>
            new InputState(MoveInput, IsSprintHeld, IsCrouchHeld, JumpTime, lookYaw, isFirstView);
    }
}
