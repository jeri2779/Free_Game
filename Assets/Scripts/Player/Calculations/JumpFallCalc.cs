using UnityEngine;

namespace Player
{
    // 점프 시작·바닥 붙임·중력으로 다음 점프·떨어짐 속도를 계산하는 계산 클래스
    public class JumpFallCalc
    {
        // 점프 시작 속도 공식 v = √(2·g·h) 의 2
        private const float JumpFormulaFactor = 2f;

        private readonly JumpSettings jumpSettings;
        private readonly GravitySettings gravitySettings;
        private readonly float jumpStartVelocity;

        // 중력·점프 설정을 받아 점프 시작 속도를 한 번만 계산해 둔다
        public JumpFallCalc(JumpSettings jumpSettings, GravitySettings gravitySettings)
        {
            this.jumpSettings = jumpSettings;
            this.gravitySettings = gravitySettings;
            jumpStartVelocity = Mathf.Sqrt(JumpFormulaFactor * -gravitySettings.GravityAcceleration * jumpSettings.JumpHeight);
        }

        // 이미 쓴 점프 입력이 아니고 점프 버퍼 시간 안이면 점프할 수 있다
        public bool CanJump(MoveStep moveStep, double? pressTime, double? usedJump)
        {
            return moveStep.WasGrounded && pressTime.HasValue && pressTime != usedJump
                && moveStep.CurrentTime - pressTime.Value <= jumpSettings.JumpBufferTime;
        }

        // 내려가는 중이면 바닥 붙임 속도, 올라가는 중이면 중력을 더한 속도를 계산한다
        public float GetGroundFall(float currentVelocity, float deltaTime)
        {
            if (currentVelocity < 0f)
            {
                return gravitySettings.GroundStickSpeed;
            }

            return AddGravity(currentVelocity, deltaTime);
        }

        // 점프를 시작하면 점프 시작 속도, 아니면 중력을 더한 속도를 계산한다
        public float GetAirFall(float currentVelocity, bool startsJump, float deltaTime)
        {
            if (startsJump)
            {
                return jumpStartVelocity;
            }

            return AddGravity(currentVelocity, deltaTime);
        }

        private float AddGravity(float currentVelocity, float deltaTime)
        {
            return currentVelocity + gravitySettings.GravityAcceleration * deltaTime;
        }
    }
}
