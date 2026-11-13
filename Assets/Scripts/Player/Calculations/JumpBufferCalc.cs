namespace Player
{
    // 점프 키 입력 시각과 버퍼 시간으로 점프 시작 여부와 다음에 보관할 입력 시각을 계산하는 계산 클래스
    public class JumpBufferCalc
    {
        private readonly JumpSettings jumpSettings;

        // 버퍼 시간을 읽을 점프 설정을 받아 둔다
        public JumpBufferCalc(JumpSettings jumpSettings)
        {
            this.jumpSettings = jumpSettings;
        }

        // 땅에 있고 버퍼 시간 안에 점프 키를 눌렀으면 점프 시작으로 판단한다
        public bool CheckJumpStart(bool isGrounded, double jumpPressTime, double currentTime)
        {
            return isGrounded && currentTime - jumpPressTime <= jumpSettings.JumpBufferTime;
        }

        // 점프를 시작했으면 입력 기록을 지우고, 아니면 마지막 입력 시각을 그대로 다음 보관값으로 계산한다
        public double GetNextPressTime(bool isJumpStarting, double jumpPressTime)
        {
            return isJumpStarting ? JumpBuffer.NoPressTime : jumpPressTime;
        }
    }
}
