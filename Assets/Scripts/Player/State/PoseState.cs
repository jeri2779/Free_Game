namespace Player
{
    // 모델과 카메라가 함께 표시할 두 계산 결과와 마지막 계산 시각을 보관합니다.
    public class PoseState
    {
        public MovePose PreviousPose { get; private set; }
        public MovePose CurrentPose { get; private set; }
        public double LastTickTime { get; private set; }

        public void StorePose(MovePose currentPose, double tickTime)
        {
            PreviousPose = CurrentPose;
            CurrentPose = currentPose;
            LastTickTime = tickTime;
        }

        public void ResetPose(MovePose currentPose, double tickTime)
        {
            PreviousPose = currentPose;
            CurrentPose = currentPose;
            LastTickTime = tickTime;
        }
    }
}
