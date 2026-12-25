using UnityEngine;
using UnityEngine.Rendering;

namespace Player
{
    public sealed class ThirdViewMode : ViewMode
    {
        private const int BackPriority = -1;
        private const float BackDistance = 5f;
        private readonly TurnSettings turnSettings;

        public override float LookYaw => viewRig.CameraOrbit.HorizontalAxis.Value;
        protected override bool FollowsCamera => false;
        protected override int CameraPriority => BackPriority;
        protected override ShadowCastingMode BodyShadow => ShadowCastingMode.On;

        public ThirdViewMode(ViewRig viewRig, TurnSettings turnSettings) : base(viewRig)
        {
            this.turnSettings = turnSettings;
        }

        public override void OpenView(float lookYaw, Vector3 eyePosition)
        {
            Vector3 viewForward = viewRig.CameraTransform.forward;
            Vector3 orbitStart = eyePosition - viewForward * BackDistance;
            Quaternion viewRotation = Quaternion.LookRotation(viewForward);
            viewRig.ThirdCamera.ForceCameraPosition(orbitStart, viewRotation);
            viewRig.CameraOrbit.HorizontalAxis.Value = lookYaw;
        }

        // 걷는 쪽으로 천천히 돕니다. 멈춰 있으면 보던 쪽을 봅니다.
        public override Quaternion GetRotation(Quaternion currentRotation, Vector3 wishDirection, float deltaTime)
        {
            if (wishDirection == Vector3.zero)
            {
                return currentRotation;
            }

            float currentYaw = currentRotation.eulerAngles.y;
            float targetYaw = Mathf.Atan2(wishDirection.x, wishDirection.z) * Mathf.Rad2Deg;
            float blendRate = 1f - Mathf.Exp(-deltaTime / turnSettings.TurnTime);
            float turnYaw = Mathf.LerpAngle(currentYaw, targetYaw, blendRate);
            return Quaternion.Euler(0f, turnYaw, 0f);
        }

        public override void TurnModel(Quaternion bodyRotation)
        {
            viewRig.BodyTransform.rotation = bodyRotation;
        }
    }
}
