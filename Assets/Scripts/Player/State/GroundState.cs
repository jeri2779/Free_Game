using UnityEngine;

namespace Player
{
    // 땅에서는 걷기, 대시, 앉기를 합니다.
    public sealed class GroundState : PlaceState
    {
        private readonly MoveCalculator moveCalc;
        private readonly JumpFallCalc fallCalc;
        private readonly GroundController groundController;
        private readonly IPoseSpeed poseSpeed;

        public override float LiftRate => 0f;

        public GroundState(MoveCalculator moveCalc, JumpFallCalc fallCalc, GroundController groundController,
            IPoseSpeed poseSpeed)
        {
            this.moveCalc = moveCalc;
            this.fallCalc = fallCalc;
            this.groundController = groundController;
            this.poseSpeed = poseSpeed;
        }

        public override MotionResult PlanMove(MoveStep moveStep)
        {
            // 둘 중 하나라도 0이면 대시가 되지 않습니다. (키, 자세)
            float sprintRate = moveStep.Input.SprintRate * poseSpeed.SprintRate;
            float targetSpeed = moveCalc.GetTargetSpeed(moveStep, poseSpeed.WalkSpeed, sprintRate);
            Vector3 walkVelocity = moveCalc.GetGroundWalk(moveStep, targetSpeed);

            MotionResult nextMotion = moveStep.LastMotion;
            nextMotion.WalkVelocity = walkVelocity;
            nextMotion.VerticalSpeed = fallCalc.GetGroundFall(moveStep);
            nextMotion.SprintRate = sprintRate;
            nextMotion.TouchesGround = true;
            nextMotion.GroundTime = moveStep.CurrentTime;
            nextMotion.KeepsMoving = moveStep.WishDirection != Vector3.zero || walkVelocity != Vector3.zero;
            return nextMotion;
        }

        public override void FinishMove()
        {
            groundController.AdjustGround();
        }
    }
}
