namespace Player
{
    // 입력으로 이동 모드를 정하는 계산 클래스
    public static class StateCalc
    {
        // 달리기 키를 함께 누르면 앉지 않는다
        public static bool WantsCrouch(InputState inputState)
        {
            return inputState.IsCrouchHeld && !inputState.IsSprintHeld;
        }

        // 일어설 자리를 기다리는 동안에는 앉기를 유지하고, 달리기는 땅에서만 한다
        public static MoveMode GetMode(InputState inputState, bool wantsCrouch, bool waitingStand, bool isGroundMove)
        {
            if (wantsCrouch || waitingStand)
            {
                return MoveMode.Crouch;
            }

            if (isGroundMove && inputState.IsSprintHeld && inputState.MoveInput.y > 0f)
            {
                return MoveMode.Sprint;
            }

            return MoveMode.Walk;
        }
    }
}
