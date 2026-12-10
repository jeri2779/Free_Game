using UnityEngine;

namespace Player
{
    // 같은 계산 결과와 보간 비율로 보이는 모델과 카메라 추적점을 갱신합니다.
    public class PoseBlender
    {
        private readonly PoseState poseState;
        private readonly BlendCalc blendCalc;
        private readonly PoseController poseController;
        private readonly TimeReader timeReader;

        public bool IsBlendDone { get; private set; }

        public PoseBlender(Transform bodyTransform, Transform smoothTarget)
        {
            poseState = new PoseState();
            blendCalc = new BlendCalc();
            poseController = new PoseController(bodyTransform, smoothTarget);
            timeReader = new TimeReader();
        }

        public void StorePose(MovePose currentPose)
        {
            double tickTime = timeReader.ReadFixedTime();
            poseState.StorePose(currentPose, tickTime);
            IsBlendDone = false;
        }

        public void ResetPose(MovePose currentPose, bool isThirdView)
        {
            double tickTime = timeReader.ReadFixedTime();
            poseState.ResetPose(currentPose, tickTime);
            ApplyPose(currentPose, isThirdView);
            IsBlendDone = true;
        }

        public void UpdatePose(bool isThirdView)
        {
            double frameTime = timeReader.ReadFrameTime();
            float tickLength = timeReader.ReadFixedStep();
            float blendRate = blendCalc.GetBlendRate(frameTime, poseState.LastTickTime, tickLength);
            MovePose previousPose = poseState.PreviousPose;
            MovePose currentPose = poseState.CurrentPose;
            Vector3 bodyPosition = blendCalc.BlendPosition(previousPose.BodyPosition, currentPose.BodyPosition, blendRate);
            Quaternion bodyRotation = blendCalc.BlendRotation(previousPose.BodyRotation, currentPose.BodyRotation, blendRate);
            Vector3 bodyScale = blendCalc.BlendPosition(previousPose.BodyScale, currentPose.BodyScale, blendRate);
            Vector3 eyePosition = blendCalc.BlendPosition(previousPose.EyePosition, currentPose.EyePosition, blendRate);
            var displayPose = new MovePose(bodyPosition, bodyRotation, bodyScale, eyePosition);
            ApplyPose(displayPose, isThirdView);
            IsBlendDone = blendRate >= 1f;
        }

        private void ApplyPose(MovePose displayPose, bool isThirdView)
        {
            poseController.ApplyBody(displayPose.BodyPosition);
            poseController.ApplyRotation(displayPose.BodyRotation, isThirdView);
            poseController.ApplyScale(displayPose.BodyScale);
            poseController.ApplyEye(displayPose.EyePosition);
        }
    }
}
