using UnityEngine;

namespace Player
{
    // 지면에서 벗어났을 때 발밑을 검사하고 걸을 수 있는 땅에 붙입니다.
    public class GroundController
    {
        private readonly BodyReader bodyReader;
        private readonly BodyMovement bodyMovement;
        private readonly SizeCalc sizeCalc;
        private readonly SnapCalc snapCalc;
        private readonly GroundReader groundReader;

        public GroundController(BodyReader bodyReader, BodyMovement bodyMovement, SizeCalc sizeCalc, LayerMask solidLayers)
        {
            this.bodyReader = bodyReader;
            this.bodyMovement = bodyMovement;
            this.sizeCalc = sizeCalc;
            float bodyRadius = bodyReader.ReadRadius();
            float stepOffset = bodyReader.ReadStepOffset();
            float skinWidth = bodyReader.ReadSkinWidth();
            float slopeLimit = bodyReader.ReadSlopeLimit();
            snapCalc = new SnapCalc(bodyRadius, stepOffset, skinWidth, slopeLimit);
            float sphereDistance = snapCalc.GetProbeRange();
            float rayDistance = snapCalc.GetLineRange();
            groundReader = new GroundReader(bodyRadius, solidLayers, sphereDistance, rayDistance);
        }

        public void AdjustGround(bool isGroundMove)
        {
            bool isStillGrounded = bodyReader.IsGrounded();
            bool isProbing = snapCalc.ShouldProbe(isGroundMove, isStillGrounded);
            Vector3 movedPosition = bodyReader.ReadPosition();
            Vector3 footCenter = sizeCalc.GetFootCenter(movedPosition);
            RaycastHit sphereHit = groundReader.ReadSphereHit(isProbing, footCenter);
            bool isSweepWalkable = snapCalc.IsWalkable(sphereHit);
            bool needsLine = snapCalc.ShouldRaycast(isProbing, isSweepWalkable);
            RaycastHit rayHit = groundReader.ReadRayHit(needsLine, footCenter);
            bool isLineWalkable = snapCalc.IsWalkable(rayHit);
            bool shouldSnap = snapCalc.ShouldSnap(isSweepWalkable, isLineWalkable);
            Vector3 snapDelta = snapCalc.GetSnapDelta(isSweepWalkable, sphereHit, rayHit);
            bodyMovement.ApplySnap(shouldSnap, snapDelta);
        }
    }
}
