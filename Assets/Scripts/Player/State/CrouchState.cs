namespace Player
{
    // 플레이어가 지금 앉아 있는지 다음 턴까지 보관하는 상태 클래스
    public class CrouchState
    {
        // 지금 앉아 있는지 돌려준다
        public bool IsCrouched { get; private set; }

        // 이번 FixedUpdate의 앉음 여부를 보관한다
        public void StoreCrouched(bool isCrouched)
        {
            IsCrouched = isCrouched;
        }
    }
}
