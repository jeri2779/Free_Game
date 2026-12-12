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

        private readonly ViewState viewState = new ViewState();
        private readonly ViewCalc viewCalc = new ViewCalc();
        private readonly ViewReader viewReader;
        private readonly TargetReader targetReader;
        private readonly ModelView modelView;

        public bool IsFirstView => viewState.IsFirstView;

        public ViewController(CinemachineCamera firstCamera, CinemachineCamera thirdCamera,
            CinemachineOrbitalFollow cameraOrbit, Transform cameraTransform, TargetReader targetReader, ModelView modelView)
        {
            this.firstCamera = firstCamera;
            this.thirdCamera = thirdCamera;
            this.cameraOrbit = cameraOrbit;
            this.targetReader = targetReader;
            this.modelView = modelView;
            firstPan = firstCamera.GetComponent<CinemachinePanTilt>();
            viewReader = new ViewReader(cameraTransform, cameraOrbit, firstPan);
            ShowStartView();
            modelView.ApplyView(IsFirstView);
        }

        public float ReadYaw()
        {
            return viewReader.ReadLookYaw(IsFirstView);
        }

        public void ChangeView(float lookYaw)
        {
            bool isFirstView = viewCalc.GetNextView(IsFirstView);
            ApplyView(isFirstView, lookYaw);
            modelView.ApplyView(isFirstView);
            viewState.StoreFirstView(isFirstView);
        }

        // 시점에 필요한 값만 읽어 해당 카메라에 전달합니다.
        private void ApplyView(bool isFirstView, float lookYaw)
        {
            if (isFirstView)
            {
                ShowFirstView(lookYaw);
                return;
            }

            Vector3 viewForward = viewReader.ReadForward();
            Vector3 targetPosition = targetReader.ReadPosition();
            Vector3 orbitStart = viewCalc.GetOrbitStart(targetPosition, viewForward);
            Quaternion orbitLook = viewCalc.GetOrbitLook(viewForward);
            ShowThirdView(orbitStart, orbitLook, lookYaw);
            modelView.ResetRotation();
        }

        // 좌우 각도를 이어받은 1인칭 카메라가 화면을 맡게 합니다.
        private void ShowFirstView(float lookYaw)
        {
            firstPan.PanAxis.Value = lookYaw;
            firstCamera.Priority = FrontPriority;
        }

        // 3인칭 카메라가 이어받을 위치와 회전을 적용합니다.
        private void ShowThirdView(Vector3 orbitStart, Quaternion orbitLook, float lookYaw)
        {
            thirdCamera.ForceCameraPosition(orbitStart, orbitLook);
            cameraOrbit.HorizontalAxis.Value = lookYaw;
            ShowStartView();
        }

        // 3인칭 카메라가 화면을 맡게 합니다.
        private void ShowStartView()
        {
            firstCamera.Priority = BackPriority;
        }
    }
}
