namespace Player
{
    // 캐릭터가 마지막으로 땅에 닿아 있던 FixedUpdate 시각을 다음 턴까지 보관하는 상태 클래스
    public class GroundState
    {
        // 마지막으로 땅에 닿아 있던 시각(초)을 돌려준다
        public double LastGroundTime { get; private set; }

        // 이번 FixedUpdate의 마지막 땅 닿음 시각을 보관한다
        public void StoreGroundTime(double groundTime)
        {
            LastGroundTime = groundTime;
        }
    }
}
