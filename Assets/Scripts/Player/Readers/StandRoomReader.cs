using UnityEngine;

namespace Player
{
    // 일어선 캐릭터 판정의 공간이 비어 있는지(일어설 자리가 있는지) 읽어 알려주는 읽기 클래스
    public class StandRoomReader
    {
        private readonly float bodyRadius;
        private readonly LayerMask ceilingLayers;

        // 캐릭터 반지름과 천장으로 볼 층을 받아 둔다
        public StandRoomReader(float bodyRadius, LayerMask ceilingLayers)
        {
            this.bodyRadius = bodyRadius;
            this.ceilingLayers = ceilingLayers;
        }

        // 일어선 캐릭터 판정의 공간에 천장으로 볼 물체가 없으면 자리가 있다고 돌려준다
        public bool HasStandRoom(bool wantsStand, Vector3 bottomPoint, Vector3 topPoint)
        {
            if (!wantsStand)
            {
                return true;
            }

            return !Physics.CheckCapsule(bottomPoint, topPoint, bodyRadius, ceilingLayers, QueryTriggerInteraction.Ignore);
        }
    }
}
