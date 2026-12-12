using UnityEngine;

namespace Player
{
    // 이동과 점프 속도를 계산하고 충돌이 반영된 수평 속도를 다음 이동에 사용합니다.
    public class MotionController
    {
        private readonly JumpBuffer jumpBuffer = new JumpBuffer();
        private readonly VelocityState velocityState = new VelocityState();
        private readonly DirectionCalc directionCalc = new DirectionCalc();
        private readonly TickCalc tickCalc = new TickCalc();
        private readonly MoveDeltaCalc moveDeltaCalc = new MoveDeltaCalc();
        private readonly JumpBufferCalc jumpBufferCalc;
        private readonly JumpFallCalc jumpFallCalc;
        private readonly MoveCalculator moveCalculator;
        private readonly SpeedCalc speedCalc;

        public bool IsSprinting { get; private set; }
        public bool IsGroundMove { get; private set; }
        public bool ShouldRunMove { get; private set; }
        public Vector3 WishDirection { get; private set; }
        public Vector3 MoveDelta { get; private set; }
        public float VerticalSpeed => velocityState.VerticalSpeed;
        public float WalkSpeed => velocityState.WalkSpeed;
        public Vector3 ActualWalk => velocityState.WalkVelocity;

        public MotionController(GroundSettings groundSettings, AirSettings airSettings,
            JumpSettings jumpSettings, GravitySettings gravitySettings,
            CrouchSettings crouchSettings, SprintSettings sprintSettings)
        {
            jumpBufferCalc = new JumpBufferCalc(jumpSettings);
            jumpFallCalc = new JumpFallCalc(jumpSettings, gravitySettings);
            moveCalculator = new MoveCalculator(groundSettings, airSettings);
            speedCalc = new SpeedCalc(groundSettings, crouchSettings, sprintSettings);
        }

        public void PressJump(double pressTime)
        {
            jumpBuffer.StorePressTime(pressTime);
        }

        public void PrepareMove(Vector2 moveInput, bool sprintHeld, bool isGrounded,
            bool isCrouched, bool waitingStand, float lookYaw, double currentTime, float deltaTime)
        {
            IsSprinting = speedCalc.IsSprinting(sprintHeld, moveInput, isCrouched);
            float targetSpeed = speedCalc.GetTargetSpeed(IsSprinting, isCrouched, WalkSpeed, deltaTime);
            bool isJumpStarting = jumpBufferCalc.CanStartJump(isGrounded, jumpBuffer.LastPressTime, currentTime);
            WishDirection = directionCalc.GetDirection(moveInput, lookYaw);
            IsGroundMove = moveCalculator.CheckGroundMove(isGrounded, isJumpStarting);
            Vector3 walkVelocity = moveCalculator.GetWalkVelocity(ActualWalk, WalkSpeed, WishDirection,
                IsGroundMove, targetSpeed, deltaTime);
            float verticalSpeed = jumpFallCalc.GetFallVelocity(VerticalSpeed, IsGroundMove, isJumpStarting, deltaTime);
            ShouldRunMove = tickCalc.ShouldRunMove(moveInput, walkVelocity, IsGroundMove, waitingStand);
            MoveDelta = moveDeltaCalc.GetMoveDelta(walkVelocity, verticalSpeed, deltaTime);
            velocityState.StoreVertical(verticalSpeed);
            jumpBuffer.StorePressTime(jumpBufferCalc.GetNextPressTime(isJumpStarting, jumpBuffer.LastPressTime));
        }

        public void RecordMove(Vector3 actualVelocity)
        {
            Vector3 actualWalk = moveCalculator.GetActualWalk(actualVelocity);
            velocityState.StoreWalk(actualWalk, actualWalk.magnitude);
        }
    }
}
