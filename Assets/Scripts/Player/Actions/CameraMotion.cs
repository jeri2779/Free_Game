using Unity.Cinemachine;
using UnityEngine;

namespace Player
{
    // 계산된 카메라 눈 위치를 기준점에 넣고, 카메라 궤도의 거리 배율 목표를 바꿔 Cinemachine이 부드럽게 멀어지거나 돌아오게 하는 적용 클래스
    public class CameraMotion
    {
        // 평소 카메라 거리 배율 (궤도 원래 크기)
        private const float NormalScale = 1f;

        // 목표 거리 배율로 기다림 없이 바로 옮겨 가기 시작하게 하는 대기 시간(초)
        private const float NoWaitTime = 0f;

        private readonly CinemachineOrbitalFollow cameraOrbit;
        private readonly Transform eyeTransform;
        private readonly float farScale;

        // 거리 배율을 바꿀 카메라 궤도, 카메라가 따라가는 눈 기준점, 질주 때 거리 배율을 받아 둔다
        public CameraMotion(CinemachineOrbitalFollow cameraOrbit, Transform eyeTransform, float farScale)
        {
            this.cameraOrbit = cameraOrbit;
            this.eyeTransform = eyeTransform;
            this.farScale = farScale;
        }

        // 계산된 눈 위치를 카메라가 따라가는 기준점에 적용한다
        public void ApplyEye(bool isPoseChanged, Vector3 eyePosition)
        {
            if (isPoseChanged)
            {
                eyeTransform.localPosition = eyePosition;
            }
        }

        // 거리 배율의 범위와, 목표 배율로 옮겨 가는 시간을 카메라 궤도에 넣는다
        public void ApplySetup(float cameraTime)
        {
            cameraOrbit.RadialAxis.Range = new Vector2(NormalScale, farScale);
            cameraOrbit.RadialAxis.Recentering.Enabled = true;
            cameraOrbit.RadialAxis.Recentering.Wait = NoWaitTime;
            cameraOrbit.RadialAxis.Recentering.Time = cameraTime;
        }

        // 거리 배율 목표를 평소 배율로 바꿔 카메라가 부드럽게 돌아오게 한다
        public void ResetDistance()
        {
            cameraOrbit.RadialAxis.Center = NormalScale;
        }

        // 거리 상태가 바뀔 때만 카메라의 목표 배율을 적용합니다.
        public void ApplyRange(bool useFarDistance, bool usedFarDistance)
        {
            if (useFarDistance != usedFarDistance)
            {
                cameraOrbit.RadialAxis.Center = useFarDistance ? farScale : NormalScale;
            }
        }
    }
}
