namespace Player
{
    // 마지막으로 점프 키를 누른 FixedUpdate 시각을 다음 턴까지 보관하는 상태 클래스
    public class JumpBuffer
    {
        // 점프 키 입력 기록이 없음을 뜻하는 시각 (어떤 지금 시각과 빼도 버퍼 시간보다 크다)
        public const double NoPressTime = double.NegativeInfinity;

        // 보관 중인 마지막 점프 키 입력 시각(초)을 돌려준다
        public double LastPressTime { get; private set; } = NoPressTime;

        // 마지막 점프 키 입력 시각을 보관한다
        public void StorePressTime(double pressTime)
        {
            LastPressTime = pressTime;
        }
    }
}
