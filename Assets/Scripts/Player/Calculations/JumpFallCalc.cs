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

        public float JumpSpeed { get; }

        // 중력·점프 설정을 받아 점프 시작 속도를 한 번만 계산해 둔다
        public JumpFallCalc(JumpSettings jumpSettings, GravitySettings gravitySettings)
        {
            this.jumpSettings = jumpSettings;
            this.gravitySettings = gravitySettings;
            JumpSpeed = Mathf.Sqrt(JumpFormulaFactor * -gravitySettings.GravityAcceleration * jumpSettings.JumpHeight);
        }

        // 새로 눌렀고 방금 눌렀으면 점프한다. 누른 적이 없으면 비교 결과가 거짓이다
        public bool IsJumpReady(MoveStep moveStep)
        {
            double? pressTime = moveStep.Input.JumpTime;
            bool isNewPress = pressTime != moveStep.LastMotion.UsedJump;
            bool isRecent = moveStep.CurrentTime - pressTime <= jumpSettings.JumpBufferTime;
            return isNewPress && isRecent;
        }

        // 내려가는 중이면 바닥 붙임 속도, 올라가는 중이면 중력을 더한 속도를 계산한다
        public float GetGroundFall(MoveStep moveStep)
        {
            if (moveStep.LastMotion.VerticalSpeed < 0f)
            {
                return gravitySettings.GroundStickSpeed;
            }

            return GetAirFall(moveStep);
        }

        // 중력을 더한 속도를 계산한다
        public float GetAirFall(MoveStep moveStep)
        {
            return moveStep.LastMotion.VerticalSpeed + gravitySettings.GravityAcceleration * moveStep.DeltaTime;
        }
    }
}
