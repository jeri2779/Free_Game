using UnityEngine;

namespace Player
{
    // 땅 이동 뒤 캐릭터가 땅에서 떨어졌을 때 발밑 땅으로 내려 붙일지와 붙일 거리를 계산하는 계산 클래스 (Source 엔진 StayOnGround + Unreal 직선 확인 방식)
    public class SnapCalc
    {
        private readonly float bodyRadius;
        private readonly float sphereDistance;
        private readonly float rayDistance;
        private readonly float slopeLimit;

        // 캐릭터 반지름·계단 높이·스킨 두께·걸을 수 있는 경사를 받아 구·직선으로 살펴볼 거리를 한 번만 계산해 둔다
        public SnapCalc(float bodyRadius, float stepOffset, float skinWidth, float slopeLimit)
        {
            this.bodyRadius = bodyRadius;
            this.slopeLimit = slopeLimit;
            sphereDistance = stepOffset + skinWidth;
            rayDistance = bodyRadius + sphereDistance;
        }

        // 구로 아래를 살펴볼 거리(계단 높이 + 캐릭터가 땅에서 떠 있는 스킨 두께)를 돌려준다
        public float GetProbeRange()
        {
            return sphereDistance;
        }

        // 발 중심에서 직선으로 아래를 살펴볼 거리(캐릭터 판정 바닥 기준으로 구와 같은 거리가 되도록 반지름을 더함)를 돌려준다
        public float GetLineRange()
        {
            return rayDistance;
        }

        // 땅 이동 FixedUpdate였는데 이동 뒤 땅에서 떨어졌으면 발밑을 살펴봐야 한다고 판단한다
        public bool ShouldProbe(bool isGroundMove, bool isStillGrounded)
        {
            return isGroundMove && !isStillGrounded;
        }

        // 발밑을 살펴보는 중인데 구로 찾은 땅이 걸을 수 없으면 직선으로 다시 살펴봐야 한다고 판단한다
        public bool ShouldRaycast(bool isProbing, bool isSweepWalkable)
        {
            return isProbing && !isSweepWalkable;
        }

        // 맞은 땅이 있고 그 경사가 걸을 수 있는 경사 이하면 걸을 수 있는 땅이라고 판단한다
        public bool IsWalkable(RaycastHit groundHit)
        {
            return groundHit.collider != null && Vector3.Angle(groundHit.normal, Vector3.up) <= slopeLimit;
        }

        // 구나 직선 중 하나라도 걸을 수 있는 땅을 찾았으면 붙인다고 판단한다
        public bool ShouldSnap(bool isSweepWalkable, bool isLineWalkable)
        {
            return isSweepWalkable || isLineWalkable;
        }

        // 구가 찾은 땅이면 구 거리, 아니면 직선 거리에서 반지름을 뺀 캐릭터 판정 바닥 기준 거리만큼 아래로 옮길 거리를 계산한다
        public Vector3 GetSnapDelta(bool isSweepWalkable, RaycastHit sphereHit, RaycastHit rayHit)
        {
            float lineGap = rayHit.distance - bodyRadius;
            return Vector3.down * (isSweepWalkable ? sphereHit.distance : lineGap);
        }

    }
}
