using Unity.Cinemachine;
using UnityEngine;

namespace Player
{
    // 계산된 카메라 눈 위치를 기준점에 넣고, 카메라 궤도의 거리 배율 목표를 바꿔 Cinemachine이 부드럽게 멀어지거나 돌아오게 하는 적용 클래스
    public class CameraApplier
    {
        // 평소 카메라 거리 배율 (궤도 원래 크기)
        private const float NormalScale = 1f;

        // 목표 거리 배율로 기다림 없이 바로 옮겨 가기 시작하게 하는 대기 시간(초)
        private const float NoWaitTime = 0f;

        private readonly CinemachineOrbitalFollow cameraOrbit;
        private readonly Transform eyeTransform;
        private readonly float farScale;

        // 거리 배율을 바꿀 카메라 궤도, 카메라가 따라가는 눈 기준점, 질주 때 거리 배율을 받아 둔다
        public CameraApplier(CinemachineOrbitalFollow cameraOrbit, Transform eyeTransform, float farScale)
        {
            this.cameraOrbit = cameraOrbit;
            this.eyeTransform = eyeTransform;
            this.farScale = farScale;
        }

        // 계산된 눈 위치를 카메라가 따라가는 기준점에 적용한다
        public void ApplyEye(Vector3 eyePosition)
        {
            eyeTransform.localPosition = eyePosition;
        }

        // 자세가 그대로인 박자에는 눈 기준점을 그대로 둔다
        public void KeepEye(Vector3 eyePosition)
        {
        }

        // 거리 배율의 범위와, 목표 배율로 옮겨 가는 시간을 카메라 궤도에 넣는다
        public void ApplySetup(float cameraTime)
        {
            cameraOrbit.RadialAxis.Range = new Vector2(NormalScale, farScale);
            cameraOrbit.RadialAxis.Recentering.Enabled = true;
            cameraOrbit.RadialAxis.Recentering.Wait = NoWaitTime;
            cameraOrbit.RadialAxis.Recentering.Time = cameraTime;
        }

        // 거리 배율 목표를 질주 배율로 바꿔 카메라가 부드럽게 멀어지게 한다
        public void ShowFarView()
        {
            cameraOrbit.RadialAxis.Center = farScale;
        }

        // 거리 배율 목표를 평소 배율로 바꿔 카메라가 부드럽게 돌아오게 한다
        public void ShowNearView()
        {
            cameraOrbit.RadialAxis.Center = NormalScale;
        }

        // 카메라 상태가 그대로인 박자에는 카메라를 그대로 둔다
        public void KeepView()
        {
        }
    }
}
