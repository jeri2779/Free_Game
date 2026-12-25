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
            cameraOrbit.RadialAxis.Center = NormalScale;
        }

        public void UpdateCamera(MotionResult motionResult)
        {
            cameraOrbit.RadialAxis.Center = GetDistance(motionResult);
        }

        // 벽에 막혀 제자리면 멀어지지 않습니다.
        private float GetDistance(MotionResult motionResult)
        {
            if (motionResult.ActualWalk == Vector3.zero)
            {
                return NormalScale;
            }

            return Mathf.Lerp(NormalScale, farScale, motionResult.SprintRate);
        }
    }
}
