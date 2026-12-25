using System;
using UnityEngine;

namespace Player
{
    // 기능을 연결하고 고정 간격 이동과 화면 보간의 순서를 관리합니다.
    [RequireComponent(typeof(CharacterController))]
    public class MoveSequencer : MonoBehaviour
    {
        [SerializeField] private MotionSettings motionSettings;
        [SerializeField] private Transform bodyTransform;
        [SerializeField] private Transform eyeTransform;
        [SerializeField] private AnimSettings animSettings;
        [SerializeField] private SolidSettings solidSettings;
        [SerializeField] private Animator bodyAnimator;

        private CharacterController playerBody;
        private LoopController loopController;
        private MotionController motionController;
        private CrouchController crouchController;
        private TurnCalc turnCalc;
        private Action<MoveStep> turnPlayer;
        private MotionAnimator motionAnimator;
        private PoseBlender poseBlender;
        private InputState currentInput;

        public event Action MoveStarted;
        public event Action<MotionResult> MoveFinished;
        public event Action<Vector3> PoseShown;

        private bool ShouldRunMove => motionController.NeedsMovement || crouchController.WaitingStand;

        private void Awake()
        {
            playerBody = GetComponent<CharacterController>();
            var sizeCalc = new SizeCalc(playerBody, bodyTransform.localScale, motionSettings.CrouchSettings);
            var groundController = new GroundController(playerBody, sizeCalc, solidSettings.SolidLayers);
            crouchController = new CrouchController(playerBody, sizeCalc, motionSettings, solidSettings.SolidLayers);
            motionController = new MotionController(playerBody, groundController, crouchController, motionSettings);

            turnCalc = new TurnCalc(motionSettings.TurnSettings);
            turnPlayer = TurnByWalk;
            motionAnimator = new MotionAnimator(bodyAnimator, animSettings);
            poseBlender = new PoseBlender(transform, bodyTransform, eyeTransform, sizeCalc);
            loopController = new LoopController(RunMove, UpdateVisuals);
        }

        private void OnEnable()
        {
            motionAnimator.EnableAnimation();
            ResetPose();

            // 꺼져 있는 동안 누른 점프는 버립니다.
            currentInput = currentInput.WithJump(null);
            loopController.EnableLoops();
        }

        private void OnDisable()
        {
            loopController.DisableLoops();
            motionController.ResetMovement();
            motionAnimator.StopWalking();
            MoveFinished?.Invoke(motionController.CurrentMotion);
        }

        // 키보드, 서버 어디서 온 입력이든 여기로 받습니다.
        public void StoreInput(InputState nextInput)
        {
            currentInput = nextInput;
            loopController.StartLoops();
        }

        // 보는 방향은 카메라, 서버 어디서 온 것이든 여기로 받습니다.
        public void StoreLook(float lookYaw)
        {
            currentInput = currentInput.WithLook(lookYaw);
        }

        // 다음 이동을 이 방향에서 시작합니다.
        public void TurnToLook(float lookYaw)
        {
            Quaternion lookRotation = Quaternion.Euler(0f, lookYaw, 0f);
            motionController.StoreView(lookRotation);
        }

        public Vector3 ReadEye()
        {
            MovePose movePose = ReadPose();
            return movePose.EyePosition;
        }

        // 보간하지 않고 지금 자세를 바로 보여 줍니다.
        public void ResetDisplay()
        {
            ResetPose();
            loopController.StartLoops();
        }

        // 시선 방향을 바로 봅니다. 화면의 모델은 카메라가 돌립니다.
        public void FollowLook()
        {
            turnPlayer = TurnByLook;
            poseBlender.HoldModel();
        }

        // 걷는 쪽으로 천천히 돕니다.
        public void FollowWalk()
        {
            turnPlayer = TurnByWalk;
            poseBlender.FreeModel();
        }

        private void ResetPose()
        {
            MovePose movePose = ReadPose();
            poseBlender.ResetPose(movePose);
            PoseShown?.Invoke(poseBlender.EyePosition);
        }

        private MovePose ReadPose()
        {
            return poseBlender.ReadPose(crouchController.BodyHeight, motionController.BodyRotation);
        }

        private MoveStep ReadStep()
        {
            Vector3 wishDirection = MoveCalculator.GetDirection(currentInput.MoveInput, currentInput.LookYaw);
            return new MoveStep
            {
                Input = currentInput,
                LastMotion = motionController.CurrentMotion,
                WishDirection = wishDirection,
                WasGrounded = playerBody.isGrounded,
                CurrentTime = Time.fixedTimeAsDouble,
                DeltaTime = Time.fixedDeltaTime
            };
        }

        private void RunMove()
        {
            MoveStarted?.Invoke();
            MoveStep moveStep = ReadStep();
            RunMovement(moveStep);
            StorePose(moveStep.CurrentTime);
            loopController.FinishTick(ShouldRunMove);
        }

        private void RunMovement(MoveStep moveStep)
        {
            UpdatePlayer(moveStep);
            UpdateDisplay(motionController.CurrentMotion, moveStep);
        }

        private void UpdatePlayer(MoveStep moveStep)
        {
            motionController.UpdatePlace(moveStep);
            crouchController.UpdateCrouch(moveStep.Input.WantsCrouch, motionController.CurrentPlace.LiftRate);
            motionController.MovePlayer(moveStep);
            turnPlayer(moveStep);
        }

        private void TurnByLook(MoveStep moveStep)
        {
            Quaternion nextRotation = turnCalc.GetLookTurn(moveStep);
            motionController.TurnBody(nextRotation);
        }

        private void TurnByWalk(MoveStep moveStep)
        {
            Quaternion nextRotation = turnCalc.GetWalkTurn(moveStep, motionController.BodyRotation);
            motionController.TurnBody(nextRotation);
        }

        private void UpdateDisplay(MotionResult motionResult, MoveStep moveStep)
        {
            motionAnimator.UpdateAnimation(motionResult, moveStep.CurrentTime);
            MoveFinished?.Invoke(motionResult);
        }

        private void StorePose(double currentTime)
        {
            MovePose movePose = ReadPose();
            poseBlender.StorePose(movePose, currentTime);
        }

        private void UpdateVisuals()
        {
            poseBlender.UpdatePose();
            PoseShown?.Invoke(poseBlender.EyePosition);
            loopController.FinishFrame(poseBlender.IsBlendDone);
        }
    }
}
