using Unity.Cinemachine;
using UnityEngine;

namespace Player
{
    // 카메라가 바라보는 앞쪽·오른쪽 방향과 좌우 각도를 읽어 알려주는 읽기 클래스
    public class ViewReader
    {
        private readonly Transform cameraTransform;
        private readonly CinemachineOrbitalFollow cameraOrbit;
        private readonly CinemachinePanTilt firstPan;

        // 방향을 읽어 올 카메라를 받아 둔다
        public ViewReader(Transform cameraTransform, CinemachineOrbitalFollow cameraOrbit, CinemachinePanTilt firstPan)
        {
            this.cameraTransform = cameraTransform;
            this.cameraOrbit = cameraOrbit;
            this.firstPan = firstPan;
        }

        // 카메라 앞쪽 방향을 돌려준다
        public Vector3 ReadForward()
        {
            return cameraTransform.forward;
        }

        // 이동 계산에는 화면에 표시된 회전 대신 시점 축의 계산값을 전달합니다.
        public float ReadLookYaw(bool isFirstView)
        {
            if (isFirstView)
            {
                return firstPan.PanAxis.Value;
            }

            return cameraOrbit.HorizontalAxis.Value;
        }
    }
}
