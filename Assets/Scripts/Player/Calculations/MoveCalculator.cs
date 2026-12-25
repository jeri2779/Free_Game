using UnityEngine;

namespace Player
{
    // 땅 마찰·땅 가속·공중 가속으로 소스 엔진식 걷기 속도를 계산하는 계산 클래스
    public class MoveCalculator
    {
        private readonly GroundSettings groundSettings;
        private readonly AirSettings airSettings;
        private readonly CrouchSettings crouchSettings;
        private readonly float sprintSpeed;
        private readonly float reachRate;

        public MoveCalculator(MotionSettings settings)
        {
            groundSettings = settings.GroundSettings;
            airSettings = settings.AirSettings;
            crouchSettings = settings.CrouchSettings;
            SprintSettings sprintSettings = settings.SprintSettings;
            sprintSpeed = groundSettings.MoveSpeed * sprintSettings.SpeedScale;
            reachRate = (sprintSpeed - groundSettings.MoveSpeed) / sprintSettings.ReachTime;
        }

        public float GetTargetSpeed(bool isSprinting, bool isCrouched, float currentSpeed, float deltaTime)
        {
            if (isCrouched)
            {
                return crouchSettings.CrouchSpeed;
            }

            if (!isSprinting)
            {
                return groundSettings.MoveSpeed;
            }

            float startSpeed = Mathf.Max(currentSpeed, groundSettings.MoveSpeed);
            return Mathf.Min(startSpeed + reachRate * deltaTime, sprintSpeed);
        }

        public static Vector3 GetDistance(Vector3 walkVelocity, float verticalSpeed, float deltaTime)
        {
            return (walkVelocity + Vector3.up * verticalSpeed) * deltaTime;
        }

        public static Vector3 GetDirection(Vector2 moveInput, float lookYaw)
        {
            Quaternion lookRotation = Quaternion.AngleAxis(lookYaw, Vector3.up);
            Vector3 cameraForward = lookRotation * Vector3.forward;
            Vector3 cameraRight = lookRotation * Vector3.right;
            Vector3 forwardPlane = Vector3.ProjectOnPlane(cameraForward, Vector3.up);
            Vector3 rightPlane = Vector3.ProjectOnPlane(cameraRight, Vector3.up);
            Vector3 groundForward = forwardPlane.normalized;
            Vector3 groundRight = rightPlane.normalized;
            return groundForward * moveInput.y + groundRight * moveInput.x;
        }

        // 마찰로 줄인 뒤 목표 속도까지 땅 가속한 걷기 속도를 계산한다
        public Vector3 GetGroundWalk(MotionResult previousMotion, Vector3 wishDirection, float targetSpeed, float deltaTime)
        {
            Vector3 frictionVelocity = ReduceByFriction(previousMotion.ActualWalk, previousMotion.WalkSpeed, deltaTime);
            return AccelerateVelocity(frictionVelocity, wishDirection, targetSpeed, groundSettings.GroundAcceleration, deltaTime);
        }

        // 공중 가속 뒤 속도 상한을 넘지 않는 걷기 속도를 계산한다
        public Vector3 GetAirWalk(MotionResult previousMotion, Vector3 wishDirection, float deltaTime)
        {
            Vector3 airVelocity = AccelerateVelocity(previousMotion.ActualWalk, wishDirection, airSettings.AirPushLimit, airSettings.AirAcceleration, deltaTime);
            return Vector3.ClampMagnitude(airVelocity, airSettings.AirSpeedLimit);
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
            if (sourceLength > Vector3.kEpsilon)
            {
                return sourceVector / sourceLength;
            }

            return Vector3.zero;
        }
    }
}
