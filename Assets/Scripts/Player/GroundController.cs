using UnityEngine;

namespace Player
{
    // 걸어서 낮은 단차를 내려갈 때만 발밑을 확인합니다.
    public sealed class GroundController
    {
        private readonly CharacterController playerBody;
        private readonly SizeCalc sizeCalc;
        private readonly LayerMask solidLayers;
        private readonly float bodyRadius;
        private readonly float probeDistance;
        private readonly float slopeLimit;

        public GroundController(CharacterController playerBody, SizeCalc sizeCalc, LayerMask solidLayers)
        {
            this.playerBody = playerBody;
            this.sizeCalc = sizeCalc;
            this.solidLayers = solidLayers;
            bodyRadius = playerBody.radius;
            probeDistance = playerBody.stepOffset + playerBody.skinWidth;
            slopeLimit = playerBody.slopeLimit;
        }

        public void AdjustGround(bool isGroundMove)
        {
            if (!isGroundMove || playerBody.isGrounded)
            {
                return;
            }

            Vector3 footCenter = sizeCalc.GetFootCenter(playerBody.transform.position);
            Vector3? groundShift = GetGroundShift(footCenter);
            if (groundShift.HasValue)
            {
                playerBody.Move(groundShift.Value);
            }
        }

        private Vector3? GetGroundShift(Vector3 footCenter)
        {
            if (Physics.SphereCast(footCenter, bodyRadius, Vector3.down, out RaycastHit sphereHit,
                probeDistance, solidLayers, QueryTriggerInteraction.Ignore) && IsWalkable(sphereHit))
            {
                return Vector3.down * sphereHit.distance;
            }

            // 모서리에서는 구가 측정한 경사가 실제 바닥과 다를 수 있습니다.
            if (Physics.Raycast(footCenter, Vector3.down, out RaycastHit rayHit,
                bodyRadius + probeDistance, solidLayers, QueryTriggerInteraction.Ignore) && IsWalkable(rayHit))
            {
                return Vector3.down * (rayHit.distance - bodyRadius);
            }

            return null;
        }

        private bool IsWalkable(RaycastHit groundHit)
        {
            return Vector3.Angle(groundHit.normal, Vector3.up) <= slopeLimit;
        }
    }
}
