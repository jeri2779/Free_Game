using UnityEngine;

namespace Player
{
    // 일어선 몸 모양의 공간이 비어 있는지(일어설 자리가 있는지) 읽어 알려주는 읽기 클래스
    public class RoomReader
    {
        private readonly float bodyRadius;
        private readonly LayerMask ceilingLayers;

        // 몸 반지름과 천장으로 볼 층을 받아 둔다
        public RoomReader(float bodyRadius, LayerMask ceilingLayers)
        {
            this.bodyRadius = bodyRadius;
            this.ceilingLayers = ceilingLayers;
        }

        // 일어선 몸 모양의 공간에 천장으로 볼 물체가 없으면 자리가 있다고 돌려준다
        public bool ReadHasRoom(Vector3 bottomPoint, Vector3 topPoint)
        {
            return !Physics.CheckCapsule(bottomPoint, topPoint, bodyRadius, ceilingLayers, QueryTriggerInteraction.Ignore);
        }

        // 일어서고 싶지 않은 박자에는 물리 확인 없이 자리가 있다고 돌려준다 (앉기 판단 결과에 영향 없음)
        public bool SkipRoom(Vector3 bottomPoint, Vector3 topPoint)
        {
            return true;
        }
    }
}
