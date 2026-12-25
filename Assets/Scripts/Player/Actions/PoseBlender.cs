using System;
using UnityEngine;

namespace Player
{
    // 앉기에 맞춘 모델 크기와 카메라 높이를 구하고, 두 이동 결과 사이를 같은 비율로 보간합니다.
    public sealed class PoseBlender
    {
        private readonly Transform rootTransform;
        private readonly Transform bodyTransform;
        private readonly SizeCalc sizeCalc;
        private readonly Vector3 bodyOffset;
        private readonly Vector3 standingEye;
        private MovePose previousPose;
        private MovePose currentPose;
        private double lastTick;
        private Action<Quaternion> turnModel;

        public Vector3 EyePosition { get; private set; }
        public bool IsBlendDone { get; private set; }

        public PoseBlender(Transform rootTransform, Transform bodyTransform, Transform eyeTransform, SizeCalc sizeCalc)
        {
            this.rootTransform = rootTransform;
            this.sizeCalc = sizeCalc;
            this.bodyTransform = bodyTransform;
            bodyOffset = bodyTransform.localPosition;
            standingEye = eyeTransform.localPosition;
            turnModel = TurnModel;
        }

        // 다른 곳에서 모델을 돌리는 동안에는 회전을 건드리지 않습니다.
        public void HoldModel()
        {
            turnModel = SkipTurn;
        }

        public void FreeModel()
        {
            turnModel = TurnModel;
        }

        public MovePose ReadPose(float bodyHeight, Quaternion bodyRotation)
        {
            Vector3 modelScale = sizeCalc.GetBodyScale(bodyHeight);
            Vector3 topShift = sizeCalc.GetTopShift(bodyHeight);
            Vector3 eyeOffset = standingEye + topShift;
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

        public void ResetPose(MovePose nextPose)
        {
            StorePose(nextPose, Time.fixedTimeAsDouble);
            previousPose = nextPose;
            ApplyPose(nextPose);
            IsBlendDone = true;
        }

        public void UpdatePose()
        {
            double elapsedTime = Time.timeAsDouble - lastTick;
            float blendRate = Mathf.Clamp01((float)(elapsedTime / Time.fixedDeltaTime));
            MovePose displayPose = GetPose(blendRate);
            ApplyPose(displayPose);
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

        private void ApplyPose(MovePose displayPose)
        {
            bodyTransform.position = displayPose.BodyPosition;
            turnModel(displayPose.BodyRotation);
            bodyTransform.localScale = displayPose.BodyScale;
            EyePosition = displayPose.EyePosition;
        }

        private void TurnModel(Quaternion bodyRotation)
        {
            bodyTransform.rotation = bodyRotation;
        }

        private static void SkipTurn(Quaternion bodyRotation)
        {
        }
    }
}
