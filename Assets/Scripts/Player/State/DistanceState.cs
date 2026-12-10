namespace Player
{
    // 카메라가 지금 질주 거리(멀리)로 가 있는지 다음 턴까지 보관하는 상태 클래스
    public class DistanceState
    {
        // 지금 카메라가 멀리 있는지 돌려준다
        public bool UseFarDistance { get; private set; }

        // 이번 FixedUpdate의 카메라 멀리 여부를 보관한다
        public void StoreDistance(bool useFarDistance)
        {
            UseFarDistance = useFarDistance;
        }
    }
}
