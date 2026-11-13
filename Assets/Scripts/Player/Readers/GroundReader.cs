using UnityEngine;

namespace Player
{
    // 발밑 구와 발 바로 아래 직선을 아래로 쏴서 붙일 수 있는 땅이 어디 있는지 읽어 알려주는 읽기 클래스
    public class GroundReader
    {
        private readonly float bodyRadius;
        private readonly LayerMask groundLayers;
        private readonly float probeRange;
        private readonly float lineRange;

        // 몸 반지름·땅으로 볼 층·구로 살펴볼 거리·직선으로 살펴볼 거리를 받아 둔다
        public GroundReader(float bodyRadius, LayerMask groundLayers, float probeRange, float lineRange)
        {
            this.bodyRadius = bodyRadius;
            this.groundLayers = groundLayers;
            this.probeRange = probeRange;
            this.lineRange = lineRange;
        }

        // 발밑 구를 아래로 쏴서 맞은 땅 정보를 돌려준다 (맞은 것이 없으면 물체가 빈 정보, 법선은 모서리에서 표면 방향이 아닐 수 있다)
        public RaycastHit ReadSweepHit(Vector3 probeStart)
        {
            Physics.SphereCast(probeStart, bodyRadius, Vector3.down, out RaycastHit sweepHit, probeRange, groundLayers, QueryTriggerInteraction.Ignore);
            return sweepHit;
        }

        // 발 중심에서 바로 아래로 직선을 쏴서 맞은 땅 정보(진짜 표면 법선)를 돌려준다 (맞은 것이 없으면 물체가 빈 정보)
        public RaycastHit ReadLineHit(Vector3 probeStart)
        {
            Physics.Raycast(probeStart, Vector3.down, out RaycastHit lineHit, lineRange, groundLayers, QueryTriggerInteraction.Ignore);
            return lineHit;
        }

        // 살펴볼 필요가 없는 박자에는 물리 확인 없이 빈 땅 정보를 돌려준다 (붙이기 판단 결과에 영향 없음)
        public RaycastHit SkipGround(Vector3 probeStart)
        {
            return default;
        }
    }
}
