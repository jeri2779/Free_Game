using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

namespace Player
{
    public sealed class FirstViewMode : ViewMode
    {
        private const int FrontPriority = 1;
        private readonly CinemachinePanTilt firstPan;

        public override float LookYaw => firstPan.PanAxis.Value;
        protected override bool FollowsCamera => true;
        protected override int CameraPriority => FrontPriority;
        protected override ShadowCastingMode BodyShadow => ShadowCastingMode.ShadowsOnly;

        public FirstViewMode(ViewRig viewRig) : base(viewRig)
        {
            firstPan = viewRig.FirstCamera.GetComponent<CinemachinePanTilt>();
        }

        public override void OpenView(float lookYaw, Vector3 eyePosition)
        {
            firstPan.PanAxis.Value = lookYaw;
        }

        public override void TurnPlayer(MoveSequencer playerMover)
        {
            playerMover.FollowLook();
        }
    }
}
