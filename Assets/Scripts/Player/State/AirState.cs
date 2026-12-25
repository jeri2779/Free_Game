using UnityEngine;

namespace Player
{
    // 공중에는 대시가 없습니다.
    public class AirState : PlaceState
    {
        protected readonly JumpFallCalc fallCalc;
        private readonly MoveCalculator moveCalc;

        public override bool TouchesGround => false;
        public override float LiftRate => 1f;
        public override float SprintRate => 0f;

        public AirState(MoveCalculator moveCalc, JumpFallCalc fallCalc)
        {
            this.moveCalc = moveCalc;
            this.fallCalc = fallCalc;
        }

        public override Vector3 GetWalk(MoveStep moveStep, MotionResult lastMotion, float walkSpeed, float sprintRate)
        {
            return moveCalc.GetAirWalk(lastMotion, moveStep.WishDirection, moveStep.DeltaTime);
        }

        public override float GetFall(float currentSpeed, float deltaTime)
        {
            return fallCalc.GetAirFall(currentSpeed, deltaTime);
        }

        public override double GetGroundTime(double lastGroundTime, double currentTime)
        {
            return lastGroundTime;
        }

        public override bool KeepsMoving(MoveStep moveStep, Vector3 walkVelocity)
        {
            return true;
        }

        public override double? GetUsedJump(double? pressTime, double? usedJump)
        {
            return usedJump;
        }

        public override void FinishMove()
        {
        }
    }
}
