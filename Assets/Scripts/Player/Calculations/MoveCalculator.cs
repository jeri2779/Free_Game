using UnityEngine;

namespace Player
{
    // 땅 마찰·땅 가속·공중 가속으로 소스 엔진식 걷기 속도를 계산하는 계산 클래스
    public class MoveCalculator
    {
        private readonly GroundSettings groundSettings;
        private readonly AirSettings airSettings;
        private readonly float sprintSpeed;
        private readonly float reachRate;

        public MoveCalculator(MotionSettings settings)
        {
            groundSettings = settings.GroundSettings;
            airSettings = settings.AirSettings;
            SprintSettings sprintSettings = settings.SprintSettings;
            sprintSpeed = groundSettings.MoveSpeed * sprintSettings.SpeedScale;
            reachRate = (sprintSpeed - groundSettings.MoveSpeed) / sprintSettings.ReachTime;
        }

        // 대시하지 않으면 걷기 속도, 대시하면 대시 속도까지 조금씩 올린 속도를 계산한다
        public float GetTargetSpeed(MoveStep moveStep, float walkSpeed, float sprintRate)
        {
            float speedLimit = Mathf.Lerp(walkSpeed, sprintSpeed, sprintRate);
            float startSpeed = Mathf.Max(moveStep.LastMotion.WalkSpeed, walkSpeed);
            return Mathf.Min(startSpeed + reachRate * moveStep.DeltaTime, speedLimit);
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
        public Vector3 GetGroundWalk(MoveStep moveStep, float targetSpeed)
        {
            Vector3 frictionVelocity = ReduceByFriction(moveStep);
            return AccelerateVelocity(moveStep, frictionVelocity, targetSpeed, groundSettings.GroundAcceleration);
        }

        // 공중 가속 뒤 속도 상한을 넘지 않는 걷기 속도를 계산한다
        public Vector3 GetAirWalk(MoveStep moveStep)
        {
            Vector3 lastVelocity = moveStep.LastMotion.WalkVelocity;
            Vector3 airVelocity = AccelerateVelocity(moveStep, lastVelocity, airSettings.AirPushLimit, airSettings.AirAcceleration);
            return Vector3.ClampMagnitude(airVelocity, airSettings.AirSpeedLimit);
        }

        // 땅 마찰로 줄어든 걷기 속도를 계산한다 (멈춤 기준 속도보다 느리면 그 기준으로 더 세게 멈춘다)
        private Vector3 ReduceByFriction(MoveStep moveStep)
        {
            float currentSpeed = moveStep.LastMotion.WalkSpeed;
            float controlSpeed = Mathf.Max(currentSpeed, groundSettings.StopSpeed);
            float reducedSpeed = Mathf.Max(currentSpeed - controlSpeed * groundSettings.GroundFriction * moveStep.DeltaTime, 0f);
            return GetUnitVector(moveStep.LastMotion.WalkVelocity, currentSpeed) * reducedSpeed;
        }

        // 가고 싶은 방향으로 아직 모자란 속도만큼만 더한 속도를 계산한다 (소스 엔진 Accelerate)
        private Vector3 AccelerateVelocity(MoveStep moveStep, Vector3 currentVelocity, float speedLimit, float pushStrength)
        {
            Vector3 wishDirection = moveStep.WishDirection;
            float inputStrength = wishDirection.magnitude;
            Vector3 unitDirection = GetUnitVector(wishDirection, inputStrength);
            float alignedSpeed = Vector3.Dot(currentVelocity, unitDirection);
            float missingSpeed = Mathf.Max(speedLimit * inputStrength - alignedSpeed, 0f);
            float addableSpeed = pushStrength * groundSettings.MoveSpeed * inputStrength * moveStep.DeltaTime;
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
