using UnityEngine;

namespace Player
{
    // 이번 이동에 사용한 속도와 실제 충돌 결과를 구분합니다.
    public sealed class MotionController
    {
        private readonly CharacterController playerBody;
        private readonly MoveCalculator moveCalc;
        private readonly JumpFallCalc jumpCalc;
        private readonly TurnSettings turnSettings;
        private Vector3 actualWalk;

        public bool IsGrounded => playerBody.isGrounded;
        public bool IsSprinting { get; private set; }
        public bool IsGroundMove { get; private set; }
        public bool NeedsMovement { get; private set; }
        public float VerticalSpeed { get; private set; }
        public float WalkSpeed { get; private set; }
        public bool IsWalking => actualWalk != Vector3.zero;

        public MotionController(CharacterController playerBody, MoveCalculator moveCalc,
            JumpFallCalc jumpCalc, TurnSettings turnSettings)
        {
            this.playerBody = playerBody;
            this.moveCalc = moveCalc;
            this.jumpCalc = jumpCalc;
            this.turnSettings = turnSettings;
        }

        public void UpdateMovement(InputState inputState, bool isCrouched, bool wasGrounded, ViewController viewController)
        {
            Vector2 moveInput = inputState.MoveInput;
            float lookYaw = viewController.LookYaw;
            Vector3 wishDirection = MoveCalculator.GetDirection(moveInput, lookYaw);
            IsSprinting = inputState.IsSprintHeld && moveInput.y > 0f && !isCrouched;
            float targetSpeed = moveCalc.GetTargetSpeed(IsSprinting, isCrouched, WalkSpeed);
            UpdateJump(inputState, wasGrounded);
            Vector3 walkVelocity = moveCalc.GetWalkVelocity(actualWalk, WalkSpeed, wishDirection,
                IsGroundMove, targetSpeed, Time.fixedDeltaTime);
            NeedsMovement = moveInput != Vector2.zero || walkVelocity != Vector3.zero || !IsGroundMove;
            ApplyMovement(walkVelocity);
            UpdateTurn(viewController.IsFirstView, wishDirection, lookYaw);
        }

        private void UpdateJump(InputState inputState, bool wasGrounded)
        {
            bool startsJump = jumpCalc.CanJump(wasGrounded, inputState.JumpTime);
            IsGroundMove = wasGrounded && !startsJump;
            VerticalSpeed = jumpCalc.GetFallVelocity(VerticalSpeed, IsGroundMove, startsJump, Time.fixedDeltaTime);
            if (startsJump)
            {
                inputState.JumpTime = double.NegativeInfinity;
            }
        }

        private void ApplyMovement(Vector3 walkVelocity)
        {
            Vector3 moveDelta = (walkVelocity + Vector3.up * VerticalSpeed) * Time.fixedDeltaTime;
            playerBody.Move(moveDelta);
            // 지면 보정이 속도를 덮어쓰기 전에 기록합니다.
            actualWalk = Vector3.ProjectOnPlane(playerBody.velocity, Vector3.up);
            WalkSpeed = actualWalk.magnitude;
        }

        private void UpdateTurn(bool isFirstView, Vector3 wishDirection, float lookYaw)
        {
            if (isFirstView)
            {
                FaceView(lookYaw);
                return;
            }

            if (wishDirection != Vector3.zero)
            {
                float currentYaw = playerBody.transform.eulerAngles.y;
                float targetYaw = Mathf.Atan2(wishDirection.x, wishDirection.z) * Mathf.Rad2Deg;
                float blendRate = 1f - Mathf.Exp(-Time.fixedDeltaTime / turnSettings.TurnTime);
                FaceView(Mathf.LerpAngle(currentYaw, targetYaw, blendRate));
            }
        }

        public void FaceView(float lookYaw)
        {
            playerBody.transform.rotation = Quaternion.Euler(0f, lookYaw, 0f);
        }
    }
}
