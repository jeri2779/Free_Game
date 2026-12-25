namespace Player
{
    // 공중에는 대시가 없습니다.
    public class AirState : PlaceState
    {
        protected readonly MoveCalculator moveCalc;
        protected readonly JumpFallCalc fallCalc;

        public override float LiftRate => 1f;

        public AirState(MoveCalculator moveCalc, JumpFallCalc fallCalc)
        {
            this.moveCalc = moveCalc;
            this.fallCalc = fallCalc;
        }

        public override MotionResult PlanMove(MoveStep moveStep)
        {
            MotionResult nextMotion = moveStep.LastMotion;
            nextMotion.WalkVelocity = moveCalc.GetAirWalk(moveStep);
            nextMotion.VerticalSpeed = fallCalc.GetAirFall(moveStep);
            nextMotion.SprintRate = 0f;
            nextMotion.TouchesGround = false;
            nextMotion.KeepsMoving = true;
            return nextMotion;
        }

        public override void FinishMove()
        {
        }
    }
}
