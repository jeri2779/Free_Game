using UnityEngine;

namespace Player
{
    // 땅, 점프, 공중 중 하나를 골라 그 상태로 캐릭터를 움직입니다.
    public sealed class MotionController
    {
        private readonly CharacterController playerBody;
        private readonly JumpFallCalc fallCalc;
        private readonly PlaceState groundState;
        private readonly PlaceState jumpState;
        private readonly PlaceState airState;

        public PlaceState CurrentPlace { get; private set; }
        public MotionResult CurrentMotion { get; private set; }
        public Quaternion BodyRotation { get; private set; }
        public bool NeedsMovement { get; private set; }

        public MotionController(CharacterController playerBody, GroundController groundController, MotionSettings settings)
        {
            this.playerBody = playerBody;
            var moveCalc = new MoveCalculator(settings);
            fallCalc = new JumpFallCalc(settings.JumpSettings, settings.GravitySettings);
            groundState = new GroundState(moveCalc, fallCalc, groundController);
            jumpState = new JumpState(moveCalc, fallCalc);
            airState = new AirState(moveCalc, fallCalc);
            CurrentPlace = airState;
            BodyRotation = playerBody.transform.rotation;
        }

        public void ResetMovement()
        {
            // 공중에서 다시 켜더라도 점프와 낙하는 이어갑니다.
            CurrentMotion = new MotionResult(Vector3.zero, CurrentMotion.VerticalSpeed, 0f,
                CurrentMotion.TouchesGround, CurrentMotion.GroundTime, CurrentMotion.UsedJump);
            NeedsMovement = false;
        }

        public void UpdatePlace(MoveStep moveStep)
        {
            CurrentPlace = PickPlace(moveStep);
        }

        public void MovePlayer(MoveStep moveStep, float walkSpeed, float poseSprint)
        {
            // 셋 중 하나라도 0이면 대시가 되지 않습니다. (키, 자세, 땅)
            float sprintRate = moveStep.Input.SprintRate * poseSprint * CurrentPlace.SprintRate;
            Vector3 walkVelocity = CurrentPlace.GetWalk(moveStep, CurrentMotion, walkSpeed, sprintRate);
            float verticalSpeed = CurrentPlace.GetFall(CurrentMotion.VerticalSpeed, moveStep.DeltaTime);
            Vector3 moveDelta = MoveCalculator.GetDistance(walkVelocity, verticalSpeed, moveStep.DeltaTime);
            playerBody.Move(moveDelta);

            // 지면 보정이 속도를 덮어쓰기 전에 수평 이동만 읽습니다.
            Vector3 actualWalk = Vector3.ProjectOnPlane(playerBody.velocity, Vector3.up);
            double groundTime = CurrentPlace.GetGroundTime(CurrentMotion.GroundTime, moveStep.CurrentTime);
            double? usedJump = CurrentPlace.GetUsedJump(moveStep.Input.JumpTime, CurrentMotion.UsedJump);
            CurrentMotion = new MotionResult(actualWalk, verticalSpeed, sprintRate,
                CurrentPlace.TouchesGround, groundTime, usedJump);
            NeedsMovement = CurrentPlace.KeepsMoving(moveStep, walkVelocity);
            CurrentPlace.FinishMove();
        }

        // 시점을 바꾼 순간의 카메라 방향에서 다음 이동을 시작합니다.
        public void StoreView(Quaternion lookRotation)
        {
            BodyRotation = lookRotation;
        }

        public void TurnBody(Quaternion nextRotation)
        {
            BodyRotation = nextRotation;
            playerBody.transform.rotation = nextRotation;
        }

        // 땅인지 공중인지는 여기서만 정합니다.
        private PlaceState PickPlace(MoveStep moveStep)
        {
            if (moveStep.WasGrounded)
            {
                return PickGround(moveStep);
            }

            return airState;
        }

        private PlaceState PickGround(MoveStep moveStep)
        {
            if (fallCalc.IsJumpReady(moveStep.Input.JumpTime, CurrentMotion.UsedJump, moveStep.CurrentTime))
            {
                return jumpState;
            }

            return groundState;
        }
    }
}
