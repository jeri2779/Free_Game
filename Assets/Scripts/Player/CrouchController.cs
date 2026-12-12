using UnityEngine;

namespace Player
{
    // 일어설 공간을 확인하고 충돌체와 화면에 필요한 자세를 확정합니다.
    public class CrouchController
    {
        private readonly CrouchState crouchState = new CrouchState();
        private readonly CrouchCalc crouchCalc = new CrouchCalc();
        private readonly StandRoomReader standRoomReader;
        private readonly SizeCalc sizeCalc;
        private readonly BodySize bodySize;

        public bool IsCrouched => crouchState.IsCrouched;
        public bool WaitingStand { get; private set; }
        public bool IsPoseChanged { get; private set; }
        public Vector3 ModelScale { get; private set; }
        public Vector3 TopShift { get; private set; }

        public CrouchController(CharacterController characterController, SizeCalc sizeCalc, LayerMask solidLayers, Vector3 modelScale)
        {
            this.sizeCalc = sizeCalc;
            ModelScale = modelScale;
            bodySize = new BodySize(characterController);
            standRoomReader = new StandRoomReader(characterController.radius, solidLayers);
        }

        public void UpdateCrouch(InputState inputState, bool isGrounded, Vector3 rootPosition)
        {
            bool wasCrouched = crouchState.IsCrouched;
            bool wantsCrouch = crouchCalc.WantsCrouch(inputState.IsCrouchHeld, inputState.IsSprintHeld);
            Vector3 standShift = sizeCalc.GetStandShift(isGrounded);
            bool wantsStand = crouchCalc.WantsStand(wasCrouched, wantsCrouch);
            Vector3 standBottom = sizeCalc.GetStandBottom(rootPosition, standShift);
            Vector3 standTop = sizeCalc.GetStandTop(rootPosition, standShift);
            bool hasRoom = standRoomReader.HasStandRoom(wantsStand, standBottom, standTop);
            bool isCrouched = crouchCalc.IsCrouched(wantsCrouch, wasCrouched, hasRoom);
            WaitingStand = crouchCalc.WantsStand(isCrouched, wantsCrouch);
            IsPoseChanged = crouchCalc.HasPoseChanged(isCrouched, wasCrouched);
            ApplyPose(isCrouched, standShift);
            crouchState.StoreCrouched(isCrouched);
        }

        private void ApplyPose(bool isCrouched, Vector3 standShift)
        {
            float bodyHeight = sizeCalc.GetHeight(isCrouched);
            TopShift = sizeCalc.GetTopShift(bodyHeight);
            Vector3 bodyCenter = sizeCalc.GetCenter(bodyHeight);
            ModelScale = sizeCalc.GetBodyScale(bodyHeight);
            Vector3 poseShift = sizeCalc.GetPoseShift(isCrouched, standShift);
            bodySize.ApplySize(IsPoseChanged, bodyHeight, bodyCenter, poseShift);
        }
    }
}
