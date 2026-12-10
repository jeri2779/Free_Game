using UnityEngine;

namespace Player
{
    // 땅 마찰·땅 가속·공중 가속으로 소스 엔진식 걷기 속도를 계산하는 계산 클래스
    public class MoveCalculator
    {
        private readonly GroundSettings groundSettings;
        private readonly AirSettings airSettings;

        // 땅·공중 이동 설정을 받아 둔다
        public MoveCalculator(GroundSettings groundSettings, AirSettings airSettings)
        {
            this.groundSettings = groundSettings;
            this.airSettings = airSettings;
        }

        // 땅에 있고 이번 프레임에 점프를 시작하지 않았을 때만 땅 이동(마찰 적용)으로 판단한다
        public bool CheckGroundMove(bool isGrounded, bool isJumpStarting)
        {
            return isGrounded && !isJumpStarting;
        }

        // 땅 이동이면 마찰 뒤 목표 속도까지 땅 가속, 공중 이동이면 공중 가속 뒤 속도 상한으로 걷기 속도를 계산한다
        public Vector3 GetWalkVelocity(Vector3 currentVelocity, float currentSpeed, Vector3 wishDirection, bool isGroundMove, float targetSpeed, float deltaTime)
        {
            if (isGroundMove)
            {
                Vector3 frictionVelocity = ReduceByFriction(currentVelocity, currentSpeed, deltaTime);
                return AccelerateVelocity(frictionVelocity, wishDirection, targetSpeed, groundSettings.GroundAcceleration, deltaTime);
            }

            Vector3 airVelocity = AccelerateVelocity(currentVelocity, wishDirection, airSettings.AirPushLimit, airSettings.AirAcceleration, deltaTime);
            return Vector3.ClampMagnitude(airVelocity, airSettings.AirSpeedLimit);
        }

        // 실제로 움직인 속도에서 위아래를 뺀 걷기 속도 부분만 계산한다
        public Vector3 GetActualWalk(Vector3 actualVelocity)
        {
            return Vector3.ProjectOnPlane(actualVelocity, Vector3.up);
        }

        // 땅 마찰로 줄어든 걷기 속도를 계산한다 (멈춤 기준 속도보다 느리면 그 기준으로 더 세게 멈춘다)
        private Vector3 ReduceByFriction(Vector3 currentVelocity, float currentSpeed, float deltaTime)
        {
            float controlSpeed = Mathf.Max(currentSpeed, groundSettings.StopSpeed);
            float reducedSpeed = Mathf.Max(currentSpeed - controlSpeed * groundSettings.GroundFriction * deltaTime, 0f);
            return GetUnitVector(currentVelocity, currentSpeed) * reducedSpeed;
        }

        // 가고 싶은 방향으로 아직 모자란 속도만큼만 더한 속도를 계산한다 (소스 엔진 Accelerate)
        private Vector3 AccelerateVelocity(Vector3 currentVelocity, Vector3 wishDirection, float wishSpeedLimit, float accelerationStrength, float deltaTime)
        {
            float inputStrength = wishDirection.magnitude;
            Vector3 unitDirection = GetUnitVector(wishDirection, inputStrength);
            float alignedSpeed = Vector3.Dot(currentVelocity, unitDirection);
            float missingSpeed = Mathf.Max(wishSpeedLimit * inputStrength - alignedSpeed, 0f);
            float addableSpeed = accelerationStrength * groundSettings.MoveSpeed * inputStrength * deltaTime;
            return currentVelocity + unitDirection * Mathf.Min(addableSpeed, missingSpeed);
        }

        // 이미 구한 길이로 단위 방향을 계산한다 (Unity Vector3.normalized와 같은 식·같은 0 길이 기준이라 결과가 같다)
        private Vector3 GetUnitVector(Vector3 sourceVector, float sourceLength)
        {
            return sourceLength > Vector3.kEpsilon ? sourceVector / sourceLength : Vector3.zero;
        }
    }
}
