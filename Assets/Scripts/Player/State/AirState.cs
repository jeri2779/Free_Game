namespace Player
{
    // 몸이 마지막으로 땅에 닿아 있던 물리 박자 시각을 다음 턴까지 보관하는 상태 클래스
    public class AirState
    {
        // 마지막으로 땅에 닿아 있던 시각(초)을 돌려준다
        public double LastGroundTime { get; private set; }

        // 이번 박자의 마지막 땅 닿음 시각을 보관한다
        public void StoreGroundTime(double groundTime)
        {
            LastGroundTime = groundTime;
        }
    }
}
