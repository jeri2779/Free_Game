using UnityEngine;

namespace Player
{
    // 시점·가려는 방향·지금 캐릭터 각도로 캐릭터를 돌릴지와 이번 FixedUpdate에 캐릭터가 바라볼 좌우 각도를 계산하는 계산 클래스
    public class TurnCalc
    {
        // 목표 각도까지 남은 거리를 전부 가는 비율 (지수 보간 공식 1 − e^(−간격/시간) 의 1)
        private const float FullBlend = 1f;

        private readonly TurnSettings turnSettings;

        // 돌아가는 시간 설정을 받아 둔다
        public TurnCalc(TurnSettings turnSettings)
        {
            this.turnSettings = turnSettings;
        }

        // 1인칭이거나 가려는 방향이 있으면 캐릭터를 돌려야 한다고 판단한다 (3인칭에서 멈춘 사람은 제자리에서 돌지 않는다)
        public bool ShouldTurn(bool isFirstView, Vector3 wishDirection)
        {
            return isFirstView || wishDirection != Vector3.zero;
        }

        // 가려는 방향의 좌우 각도를 목표로 계산한다
        public float GetTargetYaw(Vector3 wishDirection)
        {
            return Mathf.Atan2(wishDirection.x, wishDirection.z) * Mathf.Rad2Deg;
        }

        // 지금 각도에서 목표 각도로 돌아가는 시간에 맞춰 이번 FixedUpdate에 바라볼 각도를 계산한다
        public float GetNextYaw(float currentYaw, float targetYaw, float deltaTime)
        {
            return Mathf.LerpAngle(currentYaw, targetYaw, FullBlend - Mathf.Exp(-deltaTime / turnSettings.TurnTime));
        }

        // 1인칭이면 카메라 좌우 각도를 그대로(Source 엔진처럼 캐릭터가 시선과 같은 방향), 아니면 천천히 돌아간 각도를 캐릭터 각도로 계산한다
        public float GetBodyYaw(bool isFirstView, float viewYaw, float turnYaw)
        {
            return isFirstView ? viewYaw : turnYaw;
        }

    }
}
