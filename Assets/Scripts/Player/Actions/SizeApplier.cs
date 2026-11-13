using UnityEngine;

namespace Player
{
    // 계산된 몸 높이·중심·보이는 크기·옮길 거리를 플레이어 몸(CharacterController)과 보이는 몸에 적용하는 적용 클래스
    public class SizeApplier
    {
        private readonly CharacterController characterController;
        private readonly Transform bodyTransform;

        // 크기를 바꿀 CharacterController와 보이는 몸을 받아 둔다
        public SizeApplier(CharacterController characterController, Transform bodyTransform)
        {
            this.characterController = characterController;
            this.bodyTransform = bodyTransform;
        }

        // 충돌 몸과 보이는 몸(발 기준이라 크기만)을 바꾸고, 몸을 옮긴 위치를 물리 세계에 바로 맞춘다
        public void ApplySize(float bodyHeight, Vector3 bodyCenter, Vector3 bodyScale, Vector3 poseShift)
        {
            characterController.height = bodyHeight;
            characterController.center = bodyCenter;
            bodyTransform.localScale = bodyScale;
            characterController.transform.position += poseShift;
            Physics.SyncTransforms();
        }

        // 자세가 그대로인 박자에는 몸 크기를 그대로 둔다
        public void KeepSize(float bodyHeight, Vector3 bodyCenter, Vector3 bodyScale, Vector3 poseShift)
        {
        }
    }
}
