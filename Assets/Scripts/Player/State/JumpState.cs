namespace Player
{
    // 땅을 박차는 순간입니다. 발은 아직 땅에 있고, 움직임은 공중입니다.
    public sealed class JumpState : AirState
    {
        public override bool TouchesGround => true;
        public override float LiftRate => 0f;

        public JumpState(MoveCalculator moveCalc, JumpFallCalc fallCalc) : base(moveCalc, fallCalc)
        {
        }

        public override float GetFall(float currentSpeed, float deltaTime)
        {
            return fallCalc.JumpSpeed;
        }

        public override double GetGroundTime(double lastGroundTime, double currentTime)
        {
            return currentTime;
        }

        // 한 번 누른 점프는 한 번만 씁니다.
        public override double? GetUsedJump(double? pressTime, double? usedJump)
        {
            return pressTime;
        }
    }
}
