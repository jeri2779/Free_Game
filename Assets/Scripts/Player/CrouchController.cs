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
        public bool IsPoseChanged { get; private set; }
        public Vector3 ModelScale { get; private set; }
        public Vector3 TopShift { get; private set; }

        public CrouchController(CharacterController playerBody, SizeCalc sizeCalc, LayerMask solidLayers)
        {
            this.playerBody = playerBody;
            this.sizeCalc = sizeCalc;
            this.solidLayers = solidLayers;
            ModelScale = sizeCalc.StandScale;
        }

        // 일어서려는데 머리 위가 막혔는지 확인합니다.
        public void UpdateWaiting(bool wantsCrouch, bool wasGrounded)
        {
            standShift = sizeCalc.GetStandShift(wasGrounded);
            WaitingStand = IsCrouched && !wantsCrouch && !HasRoom();
        }

        public void UpdateCrouch(bool nextPose)
        {
            IsPoseChanged = IsCrouched != nextPose;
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
            if (!IsPoseChanged)
            {
                return;
            }

            float bodyHeight = sizeCalc.GetHeight(IsCrouched);
            ModelScale = sizeCalc.GetBodyScale(bodyHeight);
            TopShift = sizeCalc.GetTopShift(bodyHeight);
            playerBody.height = bodyHeight;
            playerBody.center = sizeCalc.GetCenter(bodyHeight);
            playerBody.transform.position += sizeCalc.GetPoseShift(IsCrouched, standShift);
            Physics.SyncTransforms();
        }
    }
}
