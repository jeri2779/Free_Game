using UnityEngine;

namespace Player
{
    // 한 번의 이동 계산에서 읽는 입력입니다. 점프는 마지막으로 누른 시각을 담습니다.
    public readonly struct InputState
    {
        public Vector2 MoveInput { get; }
        public bool IsSprintHeld { get; }
        public bool IsCrouchHeld { get; }
        public double? JumpTime { get; }
        public float LookYaw { get; }

        // 앞으로 가면서 달리기 키를 누르면 1, 아니면 0입니다.
        public float SprintRate { get; }

        // 달리기 키를 함께 누르면 앉지 않습니다.
        public bool WantsCrouch => IsCrouchHeld && !IsSprintHeld;

        internal InputState(Vector2 moveInput, bool sprintHeld, bool crouchHeld)
            : this(moveInput, sprintHeld, crouchHeld, null, 0f)
        {
        }

        private InputState(Vector2 moveInput, bool sprintHeld, bool crouchHeld, double? jumpTime,
            float lookYaw)
        {
            MoveInput = moveInput;
            IsSprintHeld = sprintHeld;
            IsCrouchHeld = crouchHeld;
            JumpTime = jumpTime;
            LookYaw = lookYaw;
            SprintRate = GetSprint(moveInput, sprintHeld);
        }

        private static float GetSprint(Vector2 moveInput, bool sprintHeld)
        {
            if (sprintHeld && moveInput.y > 0f)
            {
                return 1f;
            }

            return 0f;
        }

        internal InputState WithMove(Vector2 moveInput) =>
            new InputState(moveInput, IsSprintHeld, IsCrouchHeld, JumpTime, LookYaw);

        internal InputState WithSprint(bool isHeld) =>
            new InputState(MoveInput, isHeld, IsCrouchHeld, JumpTime, LookYaw);

        internal InputState WithCrouch(bool isHeld) =>
            new InputState(MoveInput, IsSprintHeld, isHeld, JumpTime, LookYaw);

        internal InputState WithJump(double? jumpTime) =>
            new InputState(MoveInput, IsSprintHeld, IsCrouchHeld, jumpTime, LookYaw);

        internal InputState WithLook(float lookYaw) =>
            new InputState(MoveInput, IsSprintHeld, IsCrouchHeld, JumpTime, lookYaw);
    }
}
