using UnityEngine;
using Unity.Cinemachine;

namespace Player
{
    // 앉을 때 눈높이를 맞추고 실제로 질주할 때만 카메라를 멀리 보냅니다.
    public sealed class CameraMotion
    {
        private const float NormalScale = 1f;
        private readonly CinemachineOrbitalFollow cameraOrbit;
        private readonly Transform eyeTransform;
        private readonly Vector3 standingEye;
        private readonly float farScale;
        private bool wasSprinting;

        public CameraMotion(CinemachineOrbitalFollow cameraOrbit, Transform eyeTransform, SprintSettings sprintSettings)
        {
            this.cameraOrbit = cameraOrbit;
            this.eyeTransform = eyeTransform;
            standingEye = eyeTransform.localPosition;
            farScale = sprintSettings.CameraScale;
            cameraOrbit.RadialAxis.Range = new Vector2(NormalScale, farScale);
            cameraOrbit.RadialAxis.Recentering.Enabled = true;
            cameraOrbit.RadialAxis.Recentering.Wait = 0f;
            cameraOrbit.RadialAxis.Recentering.Time = sprintSettings.CameraTime;
            cameraOrbit.RadialAxis.Center = NormalScale;
        }

        public void UpdateCamera(CrouchController crouchController, MotionController motionController)
        {
            if (crouchController.IsPoseChanged)
            {
                eyeTransform.localPosition = standingEye + crouchController.TopShift;
            }

            bool useFarDistance = motionController.IsSprinting && motionController.IsWalking;
            if (useFarDistance != wasSprinting)
            {
                cameraOrbit.RadialAxis.Center = GetDistance(useFarDistance);
                wasSprinting = useFarDistance;
            }
        }

        private float GetDistance(bool useFarDistance)
        {
            if (useFarDistance)
            {
                return farScale;
            }

            return NormalScale;
        }
    }
}
