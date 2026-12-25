using System;
using UnityEngine;

namespace Player
{
    // 서기, 앉기는 여기서만 바꿉니다.
    public sealed class CrouchController : IPoseSpeed
    {
        // 자세 하나의 값입니다.
        private sealed class BodyPose
        {
            public float BodyHeight;
            public float WalkSpeed;
            public float SprintRate;
            public Func<bool, Action> PickChange;
        }

        private readonly CharacterController playerBody;
        private readonly SizeCalc sizeCalc;
        private readonly LayerMask solidLayers;
        private readonly BodyPose standPose;
        private readonly BodyPose crouchPose;
        private BodyPose currentPose;
        private float currentLift;

        public float WalkSpeed => currentPose.WalkSpeed;

        // 대시할 수 있으면 1, 앉아서 못 하면 0입니다.
        public float SprintRate => currentPose.SprintRate;
        public float BodyHeight => currentPose.BodyHeight;
        public bool WaitingStand { get; private set; }

        public CrouchController(CharacterController playerBody, SizeCalc sizeCalc, MotionSettings motionSettings, LayerMask solidLayers)
        {
            this.playerBody = playerBody;
            this.sizeCalc = sizeCalc;
            this.solidLayers = solidLayers;
            standPose = new BodyPose
            {
                BodyHeight = sizeCalc.StandHeight,
                WalkSpeed = motionSettings.GroundSettings.MoveSpeed,
                SprintRate = 1f,
                PickChange = PickFromStand
            };
            crouchPose = new BodyPose
            {
                BodyHeight = sizeCalc.CrouchHeight,
                WalkSpeed = motionSettings.CrouchSettings.CrouchSpeed,
                SprintRate = 0f,
                PickChange = PickFromCrouch
            };
            currentPose = standPose;
        }

        public void UpdateCrouch(bool wantsCrouch, float liftRate)
        {
            currentLift = liftRate;
            Action nextChange = currentPose.PickChange(wantsCrouch);
            nextChange();
        }

        // 서 있을 때: 앉을까?
        private Action PickFromStand(bool wantsCrouch)
        {
            if (wantsCrouch)
            {
                return CrouchDown;
            }

            return KeepPose;
        }

        // 앉아 있을 때: 일어설까? 머리 위가 막혔으면 기다립니다.
        private Action PickFromCrouch(bool wantsCrouch)
        {
            if (wantsCrouch)
            {
                return KeepPose;
            }

            if (IsBlocked())
            {
                return WaitStand;
            }

            return StandUp;
        }

        private void KeepPose()
        {
            WaitingStand = false;
        }

        private void WaitStand()
        {
            WaitingStand = true;
        }

        private void CrouchDown()
        {
            ChangePose(crouchPose);
        }

        private void StandUp()
        {
            ChangePose(standPose);
        }

        private void ChangePose(BodyPose nextPose)
        {
            Vector3 poseShift = sizeCalc.GetPoseShift(currentPose.BodyHeight, nextPose.BodyHeight, currentLift);
            currentPose = nextPose;
            WaitingStand = false;
            playerBody.height = nextPose.BodyHeight;
            playerBody.center = sizeCalc.GetCenter(nextPose.BodyHeight);
            playerBody.transform.position += poseShift;
            Physics.SyncTransforms();
        }

        private bool IsBlocked()
        {
            Vector3 standShift = sizeCalc.GetPoseShift(crouchPose.BodyHeight, standPose.BodyHeight, currentLift);
            Vector3 standPosition = playerBody.transform.position + standShift;
            Vector3 standBottom = sizeCalc.GetFootCenter(standPosition);
            Vector3 standTop = sizeCalc.GetStandTop(standPosition);
            return Physics.CheckCapsule(standBottom, standTop, playerBody.radius,
                solidLayers, QueryTriggerInteraction.Ignore);
        }
    }
}
