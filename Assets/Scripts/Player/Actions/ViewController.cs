using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

namespace Player
{
    public sealed class ViewController
    {
        private const int FrontPriority = 1;
        private const int BackPriority = -1;
        private const float BackDistance = 5f;
        private readonly ViewRig viewRig;
        private readonly CinemachinePanTilt firstPan;

        public bool IsFirstView { get; private set; }

        public float LookYaw
        {
            get
            {
                if (IsFirstView)
                {
                    return firstPan.PanAxis.Value;
                }

                return viewRig.CameraOrbit.HorizontalAxis.Value;
            }
        }

        public ViewController(ViewRig viewRig)
        {
            this.viewRig = viewRig;
            firstPan = viewRig.FirstCamera.GetComponent<CinemachinePanTilt>();
        }

        public void StartView()
        {
            viewRig.FirstGain.ApplyGain(viewRig.FirstCamera);
            viewRig.ThirdGain.ApplyGain(viewRig.ThirdCamera);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void ChangeView(float lookYaw, Vector3 eyePosition)
        {
            IsFirstView = !IsFirstView;
            if (IsFirstView)
            {
                firstPan.PanAxis.Value = lookYaw;
            }
            else
            {
                Vector3 viewForward = viewRig.CameraTransform.forward;
                Vector3 orbitStart = eyePosition - viewForward * BackDistance;
                viewRig.ThirdCamera.ForceCameraPosition(orbitStart, Quaternion.LookRotation(viewForward));
                viewRig.CameraOrbit.HorizontalAxis.Value = lookYaw;
                viewRig.BodyTransform.localRotation = Quaternion.identity;
            }

            ApplyView();
        }

        public void ApplyView()
        {
            viewRig.BodyFollow.constraintActive = IsFirstView;
            if (IsFirstView)
            {
                viewRig.FirstCamera.Priority = FrontPriority;
                viewRig.BodyRenderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                return;
            }

            viewRig.FirstCamera.Priority = BackPriority;
            viewRig.BodyRenderer.shadowCastingMode = ShadowCastingMode.On;
        }
    }
}
