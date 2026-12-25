using UnityEngine;

namespace Player
{
    // 캐릭터가 볼 방향을 계산하는 계산 클래스
    public sealed class TurnCalc
    {
        private readonly TurnSettings turnSettings;

        public TurnCalc(TurnSettings turnSettings)
        {
            this.turnSettings = turnSettings;
        }

        // 시선 방향을 바로 본다
        public Quaternion GetLookTurn(MoveStep moveStep, Quaternion currentRotation)
        {
            return Quaternion.Euler(0f, moveStep.Input.LookYaw, 0f);
        }

        // 걷는 쪽으로 천천히 돈다. 멈춰 있으면 보던 쪽을 본다
        public Quaternion GetWalkTurn(MoveStep moveStep, Quaternion currentRotation)
        {
            Vector3 wishDirection = moveStep.WishDirection;
            if (wishDirection == Vector3.zero)
            {
                return currentRotation;
            }

            float currentYaw = currentRotation.eulerAngles.y;
            float targetYaw = Mathf.Atan2(wishDirection.x, wishDirection.z) * Mathf.Rad2Deg;
            float blendRate = 1f - Mathf.Exp(-moveStep.DeltaTime / turnSettings.TurnTime);
            float turnYaw = Mathf.LerpAngle(currentYaw, targetYaw, blendRate);
            return Quaternion.Euler(0f, turnYaw, 0f);
        }
    }
}
