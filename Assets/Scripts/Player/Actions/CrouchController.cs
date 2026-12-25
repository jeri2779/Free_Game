using UnityEngine;

namespace Player
{
    public sealed class CrouchController
    {
        private readonly CharacterController playerBody;
        private readonly SizeCalc sizeCalc;
        private readonly LayerMask solidLayers;
        private Vector3 standShift;

        public bool IsCrouched { get; private set; }
        public bool WaitingStand { get; private set; }

        public CrouchController(CharacterController playerBody, SizeCalc sizeCalc, LayerMask solidLayers)
        {
            this.playerBody = playerBody;
            this.sizeCalc = sizeCalc;
            this.solidLayers = solidLayers;
        }

        // 일어서려는데 머리 위가 막혔는지 확인합니다.
        public void UpdateWaiting(bool wantsCrouch, bool wasGrounded)
        {
            standShift = sizeCalc.GetStandShift(wasGrounded);
            WaitingStand = IsCrouched && !wantsCrouch && !HasRoom();
        }

        public void UpdateCrouch(bool nextPose)
        {
            if (IsCrouched == nextPose)
            {
                return;
            }

            IsCrouched = nextPose;
            ApplyPose();
        }

        private bool HasRoom()
        {
            Vector3 bodyPosition = playerBody.transform.position;
            Vector3 standBottom = sizeCalc.GetStandBottom(bodyPosition, standShift);
            Vector3 standTop = sizeCalc.GetStandTop(bodyPosition, standShift);
            return !Physics.CheckCapsule(standBottom, standTop, playerBody.radius,
                solidLayers, QueryTriggerInteraction.Ignore);
        }

        private void ApplyPose()
        {
            float bodyHeight = sizeCalc.GetHeight(IsCrouched);
            playerBody.height = bodyHeight;
            playerBody.center = sizeCalc.GetCenter(bodyHeight);
            playerBody.transform.position += sizeCalc.GetPoseShift(IsCrouched, standShift);
            Physics.SyncTransforms();
        }
    }
}
