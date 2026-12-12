using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Rendering;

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

        private const float BackDistance = 5f;
        private readonly Transform cameraTransform;
        private readonly Transform eyeTransform;

        public bool IsFirstView { get; private set; }
        public float LookYaw
        {
            get
            {
                if (IsFirstView)
                {
                    return firstPan.PanAxis.Value;
                }

                return cameraOrbit.HorizontalAxis.Value;
            }
        }

        public ViewController(CinemachineCamera firstCamera, CinemachineCamera thirdCamera,
            CinemachineOrbitalFollow cameraOrbit, Transform cameraTransform, Transform eyeTransform)
        {
            this.firstCamera = firstCamera;
            this.thirdCamera = thirdCamera;
            this.cameraOrbit = cameraOrbit;
            this.cameraTransform = cameraTransform;
            this.eyeTransform = eyeTransform;
            firstPan = firstCamera.GetComponent<CinemachinePanTilt>();
            firstCamera.Priority = BackPriority;
        }

        public void ChangeView(Transform bodyTransform)
        {
            float lookYaw = LookYaw;
            IsFirstView = !IsFirstView;
            if (IsFirstView)
            {
                firstPan.PanAxis.Value = lookYaw;
                firstCamera.Priority = FrontPriority;
                return;
            }

            Vector3 viewForward = cameraTransform.forward;
            Vector3 orbitStart = eyeTransform.position - viewForward * BackDistance;
            thirdCamera.ForceCameraPosition(orbitStart, Quaternion.LookRotation(viewForward));
            cameraOrbit.HorizontalAxis.Value = lookYaw;
            firstCamera.Priority = BackPriority;
            bodyTransform.localRotation = Quaternion.identity;
        }

        public void ApplyModel(Renderer bodyRenderer, RotationConstraint bodyFollow)
        {
            bodyFollow.constraintActive = IsFirstView;
            if (IsFirstView)
            {
                bodyRenderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                return;
            }

            bodyRenderer.shadowCastingMode = ShadowCastingMode.On;
        }
    }
}
