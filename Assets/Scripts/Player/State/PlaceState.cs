namespace Player
{
    // 땅, 점프, 공중이 함께 지키는 약속입니다. 이동 한 번을 상태가 통째로 정합니다.
    public abstract class PlaceState
    {
        // 자세가 바뀔 때 몸도 옮기면 1, 발이 땅에 붙어 있으면 0입니다.
        public abstract float LiftRate { get; }

        public abstract MotionResult PlanMove(MoveStep moveStep);

        public abstract void FinishMove();
    }
}
