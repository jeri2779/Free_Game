using System;
using UnityEngine;

namespace Player
{
    // 기능을 연결하고 고정 간격 이동과 화면 보간의 순서를 관리합니다.
    [RequireComponent(typeof(CharacterController))]
    public class MoveSequencer : MonoBehaviour
    {
        [SerializeField] private MotionSettings motionSettings;
        [SerializeField] private ViewRig viewRig;
        [SerializeField] private AnimSettings animSettings;
        [SerializeField] private SolidSettings solidSettings;
        [SerializeField] private Animator bodyAnimator;

        private CharacterController playerBody;
        private LoopController loopController;
        private MotionController motionController;
        private CrouchController crouchController;
        private ViewController viewController;
        private CameraMotion cameraMotion;
        private MotionAnimator motionAnimator;
        private PoseBlender poseBlender;
        private InputState currentInput;
        private Action turnView = SkipView;

        private bool ShouldRunMove => motionController.NeedsMovement || crouchController.WaitingStand;

        private void Awake()
        {
            playerBody = GetComponent<CharacterController>();
            var sizeCalc = new SizeCalc(playerBody, viewRig.BodyTransform.localScale, motionSettings.CrouchSettings);
            var groundController = new GroundController(playerBody, sizeCalc, solidSettings.SolidLayers);
            motionController = new MotionController(playerBody, groundController, motionSettings);
            crouchController = new CrouchController(playerBody, sizeCalc, motionSettings, solidSettings.SolidLayers);

            viewController = new ViewController(viewRig, motionSettings.TurnSettings);
            cameraMotion = new CameraMotion(viewRig.CameraOrbit, motionSettings.SprintSettings);
            motionAnimator = new MotionAnimator(bodyAnimator, animSettings);
            poseBlender = new PoseBlender(transform, viewRig, sizeCalc);
            loopController = new LoopController(RunMove, UpdateVisuals);
        }

        private void Start()
        {
            viewController.StartView();
        }

        private void OnEnable()
        {
            viewController.CurrentView.ApplyView();
            cameraMotion.EnableCamera();
            motionAnimator.EnableAnimation();
            MovePose movePose = ReadPose();
            poseBlender.ResetPose(movePose, viewController.CurrentView);

            // 꺼져 있는 동안 누른 점프는 버립니다.
            currentInput = currentInput.WithJump(null);
            turnView = TurnView;
            loopController.EnableLoops();
        }

        private void OnDisable()
        {
            turnView = SkipView;
            loopController.DisableLoops();
            motionController.ResetMovement();
            cameraMotion.ResetDistance();
            motionAnimator.StopWalking();
        }

        // 키보드, 서버 어디서 온 입력이든 여기로 받습니다.
        public void StoreInput(InputState nextInput)
        {
            currentInput = nextInput;
            loopController.StartLoops();
        }

        public void ChangeView()
        {
            turnView();
        }

        // 꺼져 있으면 시점을 바꾸지 않습니다.
        private static void SkipView()
        {
        }

        private void TurnView()
        {
            // 캐릭터는 다음 이동에서 돌고, 화면은 그 전에 카메라 방향을 보여 줍니다.
            float lookYaw = viewController.CurrentView.LookYaw;
            Quaternion lookRotation = Quaternion.Euler(0f, lookYaw, 0f);
            motionController.StoreView(lookRotation);
            MovePose movePose = ReadPose();
            viewController.ChangeView(lookYaw, movePose.EyePosition);
            poseBlender.ResetPose(movePose, viewController.CurrentView);
            loopController.StartLoops();
        }

        private MovePose ReadPose()
        {
            return poseBlender.ReadPose(crouchController.BodyHeight, motionController.BodyRotation);
        }

        private MoveStep ReadStep()
        {
            InputState inputState = ReadInput();
            Vector3 wishDirection = MoveCalculator.GetDirection(inputState.MoveInput, inputState.LookYaw);
            return new MoveStep(inputState, wishDirection, playerBody.isGrounded,
                Time.fixedTimeAsDouble, Time.fixedDeltaTime);
        }

        // 마우스만 움직이면 입력 이벤트가 오지 않아 이동할 때마다 카메라 좌우 각도를 새로 읽습니다.
        private InputState ReadInput()
        {
            float lookYaw = viewController.CurrentView.LookYaw;
            return currentInput.WithLook(lookYaw);
        }

        private void RunMove()
        {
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
            motionController.MovePlayer(moveStep, crouchController.WalkSpeed, crouchController.SprintRate);
            TurnPlayer(moveStep);
        }

        private void TurnPlayer(MoveStep moveStep)
        {
            ViewMode currentView = viewController.CurrentView;
            Quaternion nextRotation = currentView.GetRotation(motionController.BodyRotation,
                moveStep.WishDirection, moveStep.DeltaTime);
            motionController.TurnBody(nextRotation);
        }

        private void UpdateDisplay(MotionResult motionResult, MoveStep moveStep)
        {
            cameraMotion.UpdateCamera(motionResult);
            motionAnimator.UpdateAnimation(motionResult, moveStep.CurrentTime);
        }

        private void StorePose(double currentTime)
        {
            MovePose movePose = ReadPose();
            poseBlender.StorePose(movePose, currentTime);
        }

        private void UpdateVisuals()
        {
            poseBlender.UpdatePose(viewController.CurrentView);
            loopController.FinishFrame(poseBlender.IsBlendDone);
        }
    }
}
