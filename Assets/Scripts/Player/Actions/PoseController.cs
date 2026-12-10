using UnityEngine;

namespace Player
{
    // 표시할 위치·회전·크기를 모델과 카메라 추적점에 적용합니다.
    public class PoseController
    {
        private readonly Transform bodyTransform;
        private readonly Transform smoothTarget;

        // 화면에 표시할 모델과 카메라 추적점을 받아 둡니다.
        public PoseController(Transform bodyTransform, Transform smoothTarget)
        {
            this.bodyTransform = bodyTransform;
            this.smoothTarget = smoothTarget;
        }

        // 계산된 위치를 카메라가 따라가는 기준점에 적용한다
        public void ApplyEye(Vector3 smoothPosition)
        {
            smoothTarget.position = smoothPosition;
        }

        // 모델에 표시 위치를 적용합니다.
        public void ApplyBody(Vector3 bodyPosition)
        {
            bodyTransform.position = bodyPosition;
        }

        public void ApplyRotation(Quaternion bodyRotation, bool isThirdView)
        {
            if (isThirdView)
            {
                bodyTransform.rotation = bodyRotation;
            }
        }

        public void ApplyScale(Vector3 bodyScale)
        {
            bodyTransform.localScale = bodyScale;
        }
    }
}
