namespace Player
{
    // 지금 1인칭 시점인지 다음 턴까지 보관하는 상태 클래스
    public class ViewState
    {
        // 지금 1인칭 시점인지 돌려준다
        public bool IsFirstView { get; private set; }

        // 이번 턴의 1인칭 시점 여부를 보관한다
        public void StoreFirstView(bool isFirstView)
        {
            IsFirstView = isFirstView;
        }
    }
}
