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
        public bool NeedsMovement => CurrentMotion.KeepsMoving;

        public MotionController(CharacterController playerBody, GroundController groundController,
            IPoseSpeed poseSpeed, MotionSettings settings)
        {
            this.playerBody = playerBody;
            var moveCalc = new MoveCalculator(settings);
            fallCalc = new JumpFallCalc(settings.JumpSettings, settings.GravitySettings);
            groundState = new GroundState(moveCalc, fallCalc, groundController, poseSpeed);
            jumpState = new JumpState(moveCalc, fallCalc);
            airState = new AirState(moveCalc, fallCalc);
            CurrentPlace = airState;
            BodyRotation = playerBody.transform.rotation;
        }

        public void ResetMovement()
        {
            // 공중에서 다시 켜더라도 점프와 낙하는 이어갑니다.
            MotionResult nextMotion = CurrentMotion;
            nextMotion.WalkVelocity = Vector3.zero;
            nextMotion.WalkSpeed = 0f;
            nextMotion.SprintRate = 0f;
            nextMotion.KeepsMoving = false;
            CurrentMotion = nextMotion;
        }

        public void UpdatePlace(MoveStep moveStep)
        {
            CurrentPlace = PickPlace(moveStep);
        }

        public void MovePlayer(MoveStep moveStep)
        {
            CurrentMotion = CurrentPlace.PlanMove(moveStep);
            Vector3 moveDelta = CurrentMotion.GetDistance(moveStep.DeltaTime);
            playerBody.Move(moveDelta);
            StoreWalk();
            CurrentPlace.FinishMove();
        }

        // 벽에 막히면 계획보다 느려집니다. 지면 보정 전에 실제 속도를 읽습니다.
        private void StoreWalk()
        {
            MotionResult nextMotion = CurrentMotion;
            nextMotion.WalkVelocity = Vector3.ProjectOnPlane(playerBody.velocity, Vector3.up);
            nextMotion.WalkSpeed = nextMotion.WalkVelocity.magnitude;
            CurrentMotion = nextMotion;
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
            if (fallCalc.IsJumpReady(moveStep))
            {
                return jumpState;
            }

            return groundState;
        }
    }
}
