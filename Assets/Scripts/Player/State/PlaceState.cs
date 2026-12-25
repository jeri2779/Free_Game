using UnityEngine;

namespace Player
{
    // 땅, 점프, 공중이 함께 지키는 약속입니다. 땅인지에 따라 달라지는 답은 모두 여기에 있습니다.
    public abstract class PlaceState
    {
        public abstract bool TouchesGround { get; }

        // 자세가 바뀔 때 몸도 옮기면 1, 발이 땅에 붙어 있으면 0입니다.
        public abstract float LiftRate { get; }

        // 대시할 수 있으면 1, 없으면 0입니다.
        public abstract float SprintRate { get; }

        public abstract Vector3 GetWalk(MoveStep moveStep, MotionResult lastMotion, float walkSpeed, float sprintRate);

        public abstract float GetFall(float currentSpeed, float deltaTime);

        public abstract double GetGroundTime(double lastGroundTime, double currentTime);

        public abstract bool KeepsMoving(MoveStep moveStep, Vector3 walkVelocity);

        // 이미 쓴 점프 입력 시각입니다.
        public abstract double? GetUsedJump(double? pressTime, double? usedJump);

        public abstract void FinishMove();
    }
}
