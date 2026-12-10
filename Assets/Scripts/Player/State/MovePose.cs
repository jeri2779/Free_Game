using UnityEngine;

namespace Player
{
    // 같은 FixedUpdate에서 확정한 모델 위치·회전·크기와 카메라 추적 위치입니다.
    public struct MovePose
    {
        public Vector3 BodyPosition { get; }
        public Quaternion BodyRotation { get; }
        public Vector3 BodyScale { get; }
        public Vector3 EyePosition { get; }

        public MovePose(Vector3 bodyPosition, Quaternion bodyRotation, Vector3 bodyScale, Vector3 eyePosition)
        {
            BodyPosition = bodyPosition;
            BodyRotation = bodyRotation;
            BodyScale = bodyScale;
            EyePosition = eyePosition;
        }
    }
}
