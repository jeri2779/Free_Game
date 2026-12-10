namespace Player
{
    // 질주 키(Shift)·앉기 키(Ctrl)를 지금 누르고 있는지 다음 턴까지 보관하는 상태 클래스
    public class InputState
    {
        // 질주 키를 누르고 있는지 돌려준다
        public bool IsSprintHeld { get; private set; }

        // 앉기 키를 누르고 있는지 돌려준다
        public bool IsCrouchHeld { get; private set; }

        // 질주 키 누름 여부를 보관한다
        public void StoreSprintHeld(bool isHeld)
        {
            IsSprintHeld = isHeld;
        }

        // 앉기 키 누름 여부를 보관한다
        public void StoreCrouchHeld(bool isHeld)
        {
            IsCrouchHeld = isHeld;
        }
    }
}
