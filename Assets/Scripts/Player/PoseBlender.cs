using UnityEngine;

namespace Player
{
    // 앉기에 맞춘 모델 크기와 카메라 높이를 구하고, 두 이동 결과 사이를 같은 비율로 보간합니다.
    public sealed class PoseBlender
    {
        private readonly Transform rootTransform;
        private readonly Transform bodyTransform;
        private readonly Transform smoothTarget;
        private readonly SizeCalc sizeCalc;
        private readonly Vector3 bodyOffset;
        private readonly Vector3 standingEye;
        private MovePose previousPose;
        private MovePose currentPose;
        private double lastTick;

        public bool IsBlendDone { get; private set; }

        public PoseBlender(Transform rootTransform, ViewRig viewRig, SizeCalc sizeCalc)
        {
            this.rootTransform = rootTransform;
            this.sizeCalc = sizeCalc;
            bodyTransform = viewRig.BodyTransform;
            smoothTarget = viewRig.SmoothTarget;
            bodyOffset = bodyTransform.localPosition;
            standingEye = viewRig.EyeTransform.localPosition;
        }

        public MovePose ReadPose(bool isCrouched, Quaternion bodyRotation)
        {
            float bodyHeight = sizeCalc.GetHeight(isCrouched);
            Vector3 modelScale = sizeCalc.GetBodyScale(bodyHeight);
            Vector3 eyeOffset = standingEye + sizeCalc.GetTopShift(bodyHeight);
            Vector3 bodyPosition = rootTransform.TransformPoint(bodyOffset);
            Vector3 eyePosition = rootTransform.TransformPoint(eyeOffset);
            return new MovePose(bodyPosition, bodyRotation, modelScale, eyePosition);
        }

        public void StorePose(MovePose nextPose, double tickTime)
        {
            previousPose = currentPose;
            currentPose = nextPose;
            lastTick = tickTime;
            IsBlendDone = false;
        }

        public void ResetPose(MovePose nextPose, bool isThirdView)
        {
            StorePose(nextPose, Time.fixedTimeAsDouble);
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
