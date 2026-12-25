using System;
using UnityEngine;

namespace Player
{
    // 서기, 앉기는 여기서만 바꿉니다.
    public sealed class CrouchController
    {
        // 자세 하나의 값입니다.
        private sealed class BodyPose
        {
            public float BodyHeight;
            public float WalkSpeed;
            public float SprintRate;
            public Func<bool, float, Action<float>> PickChange;
        }

        private readonly CharacterController playerBody;
        private readonly SizeCalc sizeCalc;
        private readonly LayerMask solidLayers;
        private readonly BodyPose standPose;
        private readonly BodyPose crouchPose;
        private BodyPose currentPose;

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
            Action<float> nextChange = currentPose.PickChange(wantsCrouch, liftRate);
            nextChange(liftRate);
        }

        // 서 있을 때: 앉을까?
        private Action<float> PickFromStand(bool wantsCrouch, float liftRate)
        {
            if (wantsCrouch)
            {
                return CrouchDown;
            }

            return KeepPose;
        }

        // 앉아 있을 때: 일어설까? 머리 위가 막혔으면 기다립니다.
        private Action<float> PickFromCrouch(bool wantsCrouch, float liftRate)
        {
            if (wantsCrouch)
            {
                return KeepPose;
            }

            if (IsBlocked(liftRate))
            {
                return WaitStand;
            }

            return StandUp;
        }

        private void KeepPose(float liftRate)
        {
            WaitingStand = false;
        }

        private void WaitStand(float liftRate)
        {
            WaitingStand = true;
        }

        private void CrouchDown(float liftRate)
        {
            ChangePose(crouchPose, liftRate);
        }

        private void StandUp(float liftRate)
        {
            ChangePose(standPose, liftRate);
        }

        private void ChangePose(BodyPose nextPose, float liftRate)
        {
            Vector3 poseShift = sizeCalc.GetPoseShift(currentPose.BodyHeight, nextPose.BodyHeight, liftRate);
            currentPose = nextPose;
            WaitingStand = false;
            playerBody.height = nextPose.BodyHeight;
            playerBody.center = sizeCalc.GetCenter(nextPose.BodyHeight);
            playerBody.transform.position += poseShift;
            Physics.SyncTransforms();
        }

        private bool IsBlocked(float liftRate)
        {
            Vector3 standShift = sizeCalc.GetPoseShift(crouchPose.BodyHeight, standPose.BodyHeight, liftRate);
            Vector3 standPosition = playerBody.transform.position + standShift;
            Vector3 standBottom = sizeCalc.GetFootCenter(standPosition);
            Vector3 standTop = sizeCalc.GetStandTop(standPosition);
            return Physics.CheckCapsule(standBottom, standTop, playerBody.radius,
                solidLayers, QueryTriggerInteraction.Ignore);
        }
    }
}
