using UnityEngine;

namespace Player
{
    // 두 이동 결과 사이에서 모델과 카메라 추적점을 같은 비율로 보간합니다.
    public sealed class PoseBlender
    {
        private readonly Transform rootTransform;
        private readonly Transform bodyTransform;
        private readonly Transform eyeTransform;
        private readonly Transform smoothTarget;
        private readonly Vector3 bodyOffset;
        private MovePose previousPose;
        private MovePose currentPose;
        private double lastTick;

        public bool IsBlendDone { get; private set; }

        public PoseBlender(Transform rootTransform, Transform bodyTransform, Transform eyeTransform, Transform smoothTarget)
        {
            this.rootTransform = rootTransform;
            this.bodyTransform = bodyTransform;
            this.eyeTransform = eyeTransform;
            this.smoothTarget = smoothTarget;
            bodyOffset = bodyTransform.localPosition;
        }

        public MovePose ReadPose(Vector3 modelScale)
        {
            Vector3 bodyPosition = rootTransform.TransformPoint(bodyOffset);
            return new MovePose(bodyPosition, rootTransform.rotation, modelScale, eyeTransform.position);
        }

        public void StorePose(MovePose nextPose)
        {
            previousPose = currentPose;
            currentPose = nextPose;
            lastTick = Time.fixedTimeAsDouble;
            IsBlendDone = false;
        }

        public void ResetPose(MovePose nextPose, bool isThirdView)
        {
            StorePose(nextPose);
            previousPose = nextPose;
            ApplyPose(nextPose, isThirdView);
            IsBlendDone = true;
        }

        public void UpdatePose(bool isThirdView)
        {
            double elapsedTime = Time.timeAsDouble - lastTick;
            float blendRate = Mathf.Clamp01((float)(elapsedTime / Time.fixedDeltaTime));
            ApplyPose(GetPose(blendRate), isThirdView);
            IsBlendDone = blendRate >= 1f;
        }

        private MovePose GetPose(float blendRate)
        {
            return new MovePose(
                Vector3.Lerp(previousPose.BodyPosition, currentPose.BodyPosition, blendRate),
                Quaternion.Slerp(previousPose.BodyRotation, currentPose.BodyRotation, blendRate),
                Vector3.Lerp(previousPose.BodyScale, currentPose.BodyScale, blendRate),
                Vector3.Lerp(previousPose.EyePosition, currentPose.EyePosition, blendRate));
        }

        private void ApplyPose(MovePose displayPose, bool isThirdView)
        {
            bodyTransform.position = displayPose.BodyPosition;
            if (isThirdView)
            {
                bodyTransform.rotation = displayPose.BodyRotation;
            }

            bodyTransform.localScale = displayPose.BodyScale;
            smoothTarget.position = displayPose.EyePosition;
        }
    }
}
