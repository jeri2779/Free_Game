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

        internal InputState(Vector2 moveInput, bool sprintHeld, bool crouchHeld, double? jumpTime)
        {
            MoveInput = moveInput;
            IsSprintHeld = sprintHeld;
            IsCrouchHeld = crouchHeld;
            JumpTime = jumpTime;
        }

        internal InputState WithMove(Vector2 moveInput) =>
            new InputState(moveInput, IsSprintHeld, IsCrouchHeld, JumpTime);

        internal InputState WithSprint(bool isHeld) =>
            new InputState(MoveInput, isHeld, IsCrouchHeld, JumpTime);

        internal InputState WithCrouch(bool isHeld) =>
            new InputState(MoveInput, IsSprintHeld, isHeld, JumpTime);

        internal InputState WithJump(double? jumpTime) =>
            new InputState(MoveInput, IsSprintHeld, IsCrouchHeld, jumpTime);
    }
}
