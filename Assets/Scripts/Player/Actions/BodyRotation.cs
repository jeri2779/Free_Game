using UnityEngine;

namespace Player
{
    // 계산된 좌우 각도로 캐릭터 오브젝트를 돌리는 적용 클래스
    public class BodyRotation
    {
        // 캐릭터를 세운 채로 좌우로만 돌리기 위한 위아래·옆 기울기 각도
        private const float UprightAngle = 0f;

        private readonly Transform rootTransform;

        private readonly TurnCalc turnCalc;

        public BodyRotation(Transform rootTransform, TurnSettings turnSettings)
        {
            this.rootTransform = rootTransform;
            turnCalc = new TurnCalc(turnSettings);
        }

        public void UpdateTurn(bool isFirstView, Vector3 wishDirection, float currentYaw, float lookYaw, float deltaTime)
        {
            bool shouldTurn = turnCalc.ShouldTurn(isFirstView, wishDirection);
            float targetYaw = turnCalc.GetTargetYaw(wishDirection);
            float nextYaw = turnCalc.GetNextYaw(currentYaw, targetYaw, deltaTime);
            float bodyYaw = turnCalc.GetBodyYaw(isFirstView, lookYaw, nextYaw);
            ApplyTurn(shouldTurn, bodyYaw);
        }

        // 캐릭터 오브젝트가 계산된 좌우 각도를 바라보게 한다
        public void ApplyYaw(float yaw)
        {
            rootTransform.rotation = Quaternion.Euler(UprightAngle, yaw, UprightAngle);
        }

        // 회전이 필요한 이동에서만 계산된 각도를 적용합니다.
        private void ApplyTurn(bool isTurning, float yaw)
        {
            if (isTurning)
            {
                ApplyYaw(yaw);
            }
        }
    }
}
