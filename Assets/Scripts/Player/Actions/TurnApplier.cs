using UnityEngine;

namespace Player
{
    // 계산된 좌우 각도로 플레이어 몸 전체를 돌리는 적용 클래스
    public class TurnApplier
    {
        // 몸을 세운 채로 좌우로만 돌리기 위한 위아래·옆 기울기 각도
        private const float UprightAngle = 0f;

        private readonly Transform rootTransform;

        // 돌릴 플레이어 몸 전체를 받아 둔다
        public TurnApplier(Transform rootTransform)
        {
            this.rootTransform = rootTransform;
        }

        // 몸 전체가 계산된 좌우 각도를 바라보게 한다
        public void ApplyYaw(float yaw)
        {
            rootTransform.rotation = Quaternion.Euler(UprightAngle, yaw, UprightAngle);
        }

        // 가려는 방향이 없는 박자에는 몸 각도를 그대로 둔다
        public void KeepYaw(float yaw)
        {
        }
    }
}
