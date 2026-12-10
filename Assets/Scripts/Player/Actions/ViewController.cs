using Unity.Cinemachine;
using UnityEngine;

namespace Player
{
    // 시점 전환에 필요한 카메라 우선순위와 회전 축을 적용합니다.
    public class ViewController
    {
        // 3인칭 카메라(우선순위 0)보다 앞서 화면을 맡게 하는 1인칭 카메라 우선순위
        private const int FrontPriority = 1;
        // 3인칭 카메라(우선순위 0)에게 화면을 넘기는 1인칭 카메라 우선순위
        private const int BackPriority = -1;
        private readonly CinemachineCamera firstCamera;
        private readonly CinemachineCamera thirdCamera;
        private readonly CinemachineOrbitalFollow cameraOrbit;
        private readonly CinemachinePanTilt firstPan;

        // 두 카메라와 각 카메라의 좌우 회전 축을 받아 둡니다.
        public ViewController(CinemachineCamera firstCamera, CinemachineCamera thirdCamera, CinemachineOrbitalFollow cameraOrbit, CinemachinePanTilt firstPan)
        {
            this.firstCamera = firstCamera;
            this.thirdCamera = thirdCamera;
            this.cameraOrbit = cameraOrbit;
            this.firstPan = firstPan;
        }

        // 좌우 각도를 이어받은 1인칭 카메라가 화면을 맡게 합니다.
        public void ShowFirstView(float lookYaw)
        {
            firstPan.PanAxis.Value = lookYaw;
            firstCamera.Priority = FrontPriority;
        }

        // 3인칭 카메라가 이어받을 위치와 회전을 적용합니다.
        public void ShowThirdView(Vector3 orbitStart, Quaternion orbitLook, float lookYaw)
        {
            thirdCamera.ForceCameraPosition(orbitStart, orbitLook);
            cameraOrbit.HorizontalAxis.Value = lookYaw;
            ShowStartView();
        }

        // 3인칭 카메라가 화면을 맡게 합니다.
        public void ShowStartView()
        {
            firstCamera.Priority = BackPriority;
        }
    }
}
