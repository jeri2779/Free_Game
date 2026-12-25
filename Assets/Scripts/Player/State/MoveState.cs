namespace Player
{
    // 이동을 시작할 때 한 번 정한 접지 상태와 이동 모드입니다.
    public readonly struct MoveState
    {
        public MoveMode MoveMode { get; }
        public bool StartsJump { get; }
        public bool IsGroundMove { get; }
        public bool IsSprinting => MoveMode == MoveMode.Sprint;
        public bool IsCrouched => MoveMode == MoveMode.Crouch;

        public MoveState(MoveMode moveMode, bool startsJump, bool isGroundMove)
        {
            MoveMode = moveMode;
            StartsJump = startsJump;
            IsGroundMove = isGroundMove;
        }
    }
}
