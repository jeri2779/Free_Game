using UnityEngine;
using Unity.Cinemachine;

namespace Player
{
    // 실제로 질주할 때만 카메라를 멀리 보냅니다.
    public sealed class CameraMotion
    {
        private const float NormalScale = 1f;
        private readonly CinemachineOrbitalFollow cameraOrbit;
        private readonly float farScale;
        private readonly float cameraTime;
        private bool wasSprinting;

        public CameraMotion(CinemachineOrbitalFollow cameraOrbit, SprintSettings sprintSettings)
        {
            this.cameraOrbit = cameraOrbit;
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

        public void UpdateCamera(MotionResult motionResult)
        {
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
