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
        private readonly float cameraTime;
        private bool wasSprinting;

        public CameraMotion(CinemachineOrbitalFollow cameraOrbit, Transform eyeTransform, SprintSettings sprintSettings)
        {
            this.cameraOrbit = cameraOrbit;
            this.eyeTransform = eyeTransform;
            standingEye = eyeTransform.localPosition;
            farScale = sprintSettings.CameraScale;
            cameraTime = sprintSettings.CameraTime;
        }

        public void EnableCamera()
        {
            cameraOrbit.RadialAxis.Range = new Vector2(NormalScale, farScale);
            cameraOrbit.RadialAxis.Recentering.Enabled = true;
            cameraOrbit.RadialAxis.Recentering.Wait = 0f;
            cameraOrbit.RadialAxis.Recentering.Time = cameraTime;
            ResetDistance();
        }

        public void ResetDistance()
        {
            wasSprinting = false;
            cameraOrbit.RadialAxis.Center = NormalScale;
        }

        public void UpdateCamera(bool isPoseChanged, Vector3 topShift, MotionResult motionResult)
        {
            if (isPoseChanged)
            {
                eyeTransform.localPosition = standingEye + topShift;
            }

            bool useFarDistance = motionResult.IsSprinting && motionResult.IsWalking;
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
