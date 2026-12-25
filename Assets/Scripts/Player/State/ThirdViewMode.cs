using UnityEngine;
using UnityEngine.Rendering;

namespace Player
{
    public sealed class ThirdViewMode : ViewMode
    {
        private const int BackPriority = -1;
        private const float BackDistance = 5f;

        public override float LookYaw => viewRig.CameraOrbit.HorizontalAxis.Value;
        protected override bool FollowsCamera => false;
        protected override int CameraPriority => BackPriority;
        protected override ShadowCastingMode BodyShadow => ShadowCastingMode.On;

        public ThirdViewMode(ViewRig viewRig) : base(viewRig)
        {
        }

        public override void OpenView(float lookYaw, Vector3 eyePosition)
        {
            Vector3 viewForward = viewRig.CameraTransform.forward;
            Vector3 orbitStart = eyePosition - viewForward * BackDistance;
            Quaternion viewRotation = Quaternion.LookRotation(viewForward);
            viewRig.ThirdCamera.ForceCameraPosition(orbitStart, viewRotation);
            viewRig.CameraOrbit.HorizontalAxis.Value = lookYaw;
        }

        public override void TurnPlayer(MoveSequencer playerMover)
        {
            playerMover.FollowWalk();
        }
    }
}
