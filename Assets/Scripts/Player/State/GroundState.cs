using UnityEngine;

namespace Player
{
    // 땅에서는 걷기, 대시, 앉기를 합니다.
    public sealed class GroundState : PlaceState
    {
        private readonly MoveCalculator moveCalc;
        private readonly JumpFallCalc fallCalc;
        private readonly GroundController groundController;

        public override bool TouchesGround => true;
        public override float LiftRate => 0f;
        public override float SprintRate => 1f;

        public GroundState(MoveCalculator moveCalc, JumpFallCalc fallCalc, GroundController groundController)
        {
            this.moveCalc = moveCalc;
            this.fallCalc = fallCalc;
            this.groundController = groundController;
        }

        public override Vector3 GetWalk(MoveStep moveStep, MotionResult lastMotion, float walkSpeed, float sprintRate)
        {
            float targetSpeed = moveCalc.GetTargetSpeed(walkSpeed, sprintRate, lastMotion.WalkSpeed, moveStep.DeltaTime);
            return moveCalc.GetGroundWalk(lastMotion, moveStep.WishDirection, targetSpeed, moveStep.DeltaTime);
        }

        public override float GetFall(float currentSpeed, float deltaTime)
        {
            return fallCalc.GetGroundFall(currentSpeed, deltaTime);
        }

        public override double GetGroundTime(double lastGroundTime, double currentTime)
        {
            return currentTime;
        }

        public override bool KeepsMoving(MoveStep moveStep, Vector3 walkVelocity)
        {
            return moveStep.WishDirection != Vector3.zero || walkVelocity != Vector3.zero;
        }

        public override double? GetUsedJump(double? pressTime, double? usedJump)
        {
            return usedJump;
        }

        public override void FinishMove()
        {
            groundController.AdjustGround();
        }
    }
}
