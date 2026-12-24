using UnityEngine;

namespace Player
{
    public sealed class MotionController
    {
        private readonly CharacterController playerBody;
        private readonly MoveCalculator moveCalc;
        private readonly JumpFallCalc jumpCalc;
        private readonly TurnSettings turnSettings;

        public MotionResult CurrentMotion { get; private set; }
        public bool NeedsMovement { get; private set; }

        public MotionController(CharacterController playerBody, MotionSettings settings)
        {
            this.playerBody = playerBody;
            moveCalc = new MoveCalculator(settings);
            jumpCalc = new JumpFallCalc(settings.JumpSettings, settings.GravitySettings);
            turnSettings = settings.TurnSettings;
        }

        public void ResetMovement()
        {
            // 공중에서 다시 켜더라도 점프와 낙하는 이어갑니다.
            CurrentMotion = new MotionResult(Vector3.zero, CurrentMotion.VerticalSpeed,
                isSprinting: false, startedJump: false, isGroundMove: false);
            NeedsMovement = false;
        }

        public void UpdateMovement(InputState inputState, bool isCrouched, MoveStep moveStep)
        {
            bool startsJump = jumpCalc.CanJump(moveStep, inputState.JumpTime);
            bool isGroundMove = moveStep.WasGrounded && !startsJump;
            bool isSprinting = inputState.IsSprintHeld && inputState.MoveInput.y > 0f && !isCrouched;
            Vector3 wishDirection = MoveCalculator.GetDirection(inputState.MoveInput, inputState.LookYaw);
            float targetSpeed = moveCalc.GetTargetSpeed(isSprinting, isCrouched,
                CurrentMotion.WalkSpeed, moveStep.DeltaTime);
            Vector3 walkVelocity = moveCalc.GetWalkVelocity(CurrentMotion, wishDirection,
                isGroundMove, targetSpeed, moveStep.DeltaTime);
            float verticalSpeed = jumpCalc.GetFallVelocity(CurrentMotion.VerticalSpeed,
                isGroundMove, startsJump, moveStep.DeltaTime);

            Vector3 moveDelta = MoveCalculator.GetDistance(walkVelocity, verticalSpeed, moveStep.DeltaTime);
            ApplyMovement(moveDelta, wishDirection, inputState, moveStep.DeltaTime);
            CurrentMotion = new MotionResult(ReadWalk(), verticalSpeed, isSprinting, startsJump, isGroundMove);
            NeedsMovement = inputState.MoveInput != Vector2.zero || walkVelocity != Vector3.zero || !isGroundMove;
        }

        private void ApplyMovement(Vector3 moveDelta, Vector3 wishDirection, InputState inputState, float deltaTime)
        {
            playerBody.Move(moveDelta);
            UpdateTurn(inputState, wishDirection, deltaTime);
        }

        // 지면 보정이 속도를 덮어쓰기 전에 수평 이동만 읽습니다.
        private Vector3 ReadWalk()
        {
            return Vector3.ProjectOnPlane(playerBody.velocity, Vector3.up);
        }

        private void UpdateTurn(InputState inputState, Vector3 wishDirection, float deltaTime)
        {
            if (inputState.IsFirstView)
            {
                FaceView(inputState.LookYaw);
                return;
            }

            if (wishDirection != Vector3.zero)
            {
                float turnYaw = GetTurn(wishDirection, deltaTime);
                FaceView(turnYaw);
            }
        }

        private float GetTurn(Vector3 wishDirection, float deltaTime)
        {
            float currentYaw = playerBody.transform.eulerAngles.y;
            float targetYaw = Mathf.Atan2(wishDirection.x, wishDirection.z) * Mathf.Rad2Deg;
            float blendRate = 1f - Mathf.Exp(-deltaTime / turnSettings.TurnTime);
            return Mathf.LerpAngle(currentYaw, targetYaw, blendRate);
        }

        public void FaceView(float lookYaw)
        {
            playerBody.transform.rotation = Quaternion.Euler(0f, lookYaw, 0f);
        }
    }
}
