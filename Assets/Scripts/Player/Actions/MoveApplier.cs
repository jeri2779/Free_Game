using UnityEngine;

namespace Player
{
    // 계산된 이동 거리를 플레이어 몸(CharacterController)에 적용하는 적용 클래스
    public class MoveApplier
    {
        private readonly CharacterController characterController;

        // 이동을 적용할 CharacterController를 받아 둔다
        public MoveApplier(CharacterController characterController)
        {
            this.characterController = characterController;
        }

        // 계산된 이동 거리만큼 몸을 움직인다
        public void ApplyMove(Vector3 moveDelta)
        {
            characterController.Move(moveDelta);
        }

        // 붙일 필요가 없는 박자에는 몸을 그대로 둔다
        public void KeepMove(Vector3 moveDelta)
        {
        }
    }
}
