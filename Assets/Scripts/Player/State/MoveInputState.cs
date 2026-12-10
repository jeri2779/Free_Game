using UnityEngine;

namespace Player
{
    // 마지막으로 받은 이동 입력 값을 다음 턴까지 보관하는 상태 클래스
    public class MoveInputState
    {
        // 보관 중인 마지막 이동 입력 값을 돌려준다
        public Vector2 MoveInput { get; private set; }

        // 마지막 이동 입력 값을 보관한다
        public void StoreMoveInput(Vector2 moveInput)
        {
            MoveInput = moveInput;
        }
    }
}
