namespace Player
{
    // 땅을 박차는 순간입니다. 발은 아직 땅에 있고, 움직임은 공중입니다.
    public sealed class JumpState : AirState
    {
        public override float LiftRate => 0f;

        public JumpState(MoveCalculator moveCalc, JumpFallCalc fallCalc) : base(moveCalc, fallCalc)
        {
        }

        public override MotionResult PlanMove(MoveStep moveStep)
        {
            MotionResult nextMotion = moveStep.LastMotion;
            nextMotion.WalkVelocity = moveCalc.GetAirWalk(moveStep);
            nextMotion.VerticalSpeed = fallCalc.JumpSpeed;
            nextMotion.SprintRate = 0f;
            nextMotion.TouchesGround = true;
            nextMotion.GroundTime = moveStep.CurrentTime;

            // 한 번 누른 점프는 한 번만 씁니다.
            nextMotion.UsedJump = moveStep.Input.JumpTime;
            nextMotion.KeepsMoving = true;
            return nextMotion;
        }
    }
}
