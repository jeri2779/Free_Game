using UnityEngine;

namespace Player
{
    public sealed class CrouchController
    {
        private readonly CharacterController playerBody;
        private readonly SizeCalc sizeCalc;
        private readonly LayerMask solidLayers;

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

        public void UpdateCrouch(InputState inputState, bool wasGrounded)
        {
            bool wantsCrouch = inputState.IsCrouchHeld && !inputState.IsSprintHeld;
            Vector3 standShift = sizeCalc.GetStandShift(wasGrounded);
            WaitingStand = IsCrouched && !wantsCrouch && !HasRoom(standShift);
            bool nextPose = wantsCrouch || WaitingStand;
            IsPoseChanged = IsCrouched != nextPose;
            IsCrouched = nextPose;
            ApplyPose(standShift);
        }

        private bool HasRoom(Vector3 standShift)
        {
            Vector3 bodyPosition = playerBody.transform.position;
            Vector3 standBottom = sizeCalc.GetStandBottom(bodyPosition, standShift);
            Vector3 standTop = sizeCalc.GetStandTop(bodyPosition, standShift);
            return !Physics.CheckCapsule(standBottom, standTop, playerBody.radius,
                solidLayers, QueryTriggerInteraction.Ignore);
        }

        private void ApplyPose(Vector3 standShift)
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
