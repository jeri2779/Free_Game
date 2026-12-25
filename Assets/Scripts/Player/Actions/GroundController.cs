using System;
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

        public void AdjustGround()
        {
            Vector3? groundShift = GetGroundShift();
            Action<Vector3?> nextStep = PickStep(groundShift);
            nextStep(groundShift);
        }

        private Action<Vector3?> PickStep(Vector3? groundShift)
        {
            if (groundShift.HasValue)
            {
                return StepDown;
            }

            return SkipStep;
        }

        private void StepDown(Vector3? groundShift)
        {
            playerBody.Move(groundShift.Value);
        }

        private static void SkipStep(Vector3? groundShift)
        {
        }

        private Vector3? GetGroundShift()
        {
            if (playerBody.isGrounded)
            {
                return null;
            }

            Vector3 footCenter = sizeCalc.GetFootCenter(playerBody.transform.position);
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
