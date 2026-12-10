using UnityEngine;

namespace Player
{
    // 계산된 높이·중심·자세 변경 거리를 충돌 판정에 적용합니다.
    public class BodySize
    {
        private readonly CharacterController characterController;

        // 크기를 바꿀 충돌 판정을 받아 둡니다.
        public BodySize(CharacterController characterController)
        {
            this.characterController = characterController;
        }

        // 충돌 판정의 크기와 위치를 바꾸고 물리 세계에 반영합니다.
        public void ApplySize(bool isPoseChanged, float bodyHeight, Vector3 bodyCenter, Vector3 poseShift)
        {
            if (!isPoseChanged)
            {
                return;
            }

            characterController.height = bodyHeight;
            characterController.center = bodyCenter;
            characterController.transform.position += poseShift;
            Physics.SyncTransforms();
        }

    }
}
