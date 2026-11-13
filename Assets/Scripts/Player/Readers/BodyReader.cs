using UnityEngine;

namespace Player
{
    // 플레이어 몸(CharacterController)의 땅 닿음 여부·실제 속도·위치·크기와 보이는 몸 크기를 읽어 알려주는 읽기 클래스
    public class BodyReader
    {
        private readonly CharacterController characterController;
        private readonly Transform bodyTransform;

        // 상태를 읽어 올 CharacterController와 보이는 몸을 받아 둔다
        public BodyReader(CharacterController characterController, Transform bodyTransform)
        {
            this.characterController = characterController;
            this.bodyTransform = bodyTransform;
        }

        // 몸이 지금 땅에 닿아 있는지 돌려준다
        public bool ReadIsGrounded()
        {
            return characterController.isGrounded;
        }

        // 몸이 마지막으로 실제로 움직인 속도를 돌려준다
        public Vector3 ReadVelocity()
        {
            return characterController.velocity;
        }

        // 몸의 지금 위치(월드 좌표)를 돌려준다
        public Vector3 ReadPosition()
        {
            return characterController.transform.position;
        }

        // 몸의 지금 높이(미터)를 돌려준다
        public float ReadHeight()
        {
            return characterController.height;
        }

        // 몸의 지금 중심(몸 기준 좌표)을 돌려준다
        public Vector3 ReadCenter()
        {
            return characterController.center;
        }

        // 몸의 반지름(미터)을 돌려준다
        public float ReadRadius()
        {
            return characterController.radius;
        }

        // 몸이 오르내릴 수 있는 계단 높이(미터)를 돌려준다
        public float ReadStepOffset()
        {
            return characterController.stepOffset;
        }

        // 몸이 땅에서 떠 있는 스킨 두께(미터)를 돌려준다
        public float ReadSkinWidth()
        {
            return characterController.skinWidth;
        }

        // 몸이 걸을 수 있는 가장 가파른 경사(도)를 돌려준다
        public float ReadSlopeLimit()
        {
            return characterController.slopeLimit;
        }

        // 몸이 지금 바라보는 좌우 각도(도)를 돌려준다
        public float ReadYaw()
        {
            return characterController.transform.eulerAngles.y;
        }

        // 보이는 몸이 지금 바라보는 좌우 각도(도, 1인칭에서는 시선을 따라 돈 각도)를 돌려준다
        public float ReadBodyYaw()
        {
            return bodyTransform.eulerAngles.y;
        }

        // 보이는 몸의 지금 크기를 돌려준다
        public Vector3 ReadBodyScale()
        {
            return bodyTransform.localScale;
        }
    }
}
