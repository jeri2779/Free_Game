using UnityEngine;

namespace Player
{
    // 계산된 이동 거리를 캐릭터(CharacterController)에 적용하는 적용 클래스
    public class BodyMovement
    {
        private readonly CharacterController characterController;

        // 이동을 적용할 CharacterController를 받아 둔다
        public BodyMovement(CharacterController characterController)
        {
            this.characterController = characterController;
        }

        // 계산된 이동 거리만큼 캐릭터를 움직인다
        public void ApplyMove(Vector3 moveDelta)
        {
            characterController.Move(moveDelta);
        }

        // 붙일 땅이 있을 때만 추가 이동을 적용합니다.
        public void ApplySnap(bool isSnapping, Vector3 snapDelta)
        {
            if (isSnapping)
            {
                characterController.Move(snapDelta);
            }
        }
    }
}
