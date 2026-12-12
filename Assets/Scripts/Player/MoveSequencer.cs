using UnityEngine;
using UnityEngine.Serialization;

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
        [FormerlySerializedAs("playerInputReader")] [SerializeField] private InputReader inputReader;
        [SerializeField] private Animator bodyAnimator;

        private CharacterController playerBody;
        private LoopController loopController;
        private CrouchController crouchController;
        private MotionController motionController;
        private GroundController groundController;
        private ViewController viewController;
        private CameraMotion cameraMotion;
        private MotionAnimator motionAnimator;
        private PoseBlender poseBlender;

        public bool IsFirstView => viewController.IsFirstView;
        public bool ShouldRunMove => isActiveAndEnabled && (motionController.NeedsMovement || crouchController.WaitingStand);

        private void Awake()
        {
            playerBody = GetComponent<CharacterController>();
            var sizeCalc = new SizeCalc(playerBody, viewRig.BodyTransform.localScale, motionSettings.CrouchSettings);
            crouchController = new CrouchController(playerBody, sizeCalc, solidSettings.SolidLayers);
            groundController = new GroundController(playerBody, sizeCalc, solidSettings.SolidLayers);
            motionController = new MotionController(playerBody, motionSettings);

            viewController = new ViewController(viewRig);
            cameraMotion = new CameraMotion(viewRig.CameraOrbit, viewRig.EyeTransform, motionSettings.SprintSettings);
            motionAnimator = new MotionAnimator(bodyAnimator, animSettings);
            poseBlender = new PoseBlender(transform, viewRig);
            loopController = new LoopController(RunMove, UpdateVisuals);
        }

        private void OnEnable()
        {
            viewController.ApplyView();
            cameraMotion.EnableCamera();
            motionAnimator.EnableAnimation();
            ResetDisplay();
            inputReader.RefreshInput();
            inputReader.InputChanged += loopController.StartLoops;
            inputReader.ViewToggled += ChangeView;
            loopController.EnableLoop();
        }

        private void OnDisable()
        {
            inputReader.InputChanged -= loopController.StartLoops;
            inputReader.ViewToggled -= ChangeView;
            loopController.DisableLoop();
            inputReader.ClearInput();
            motionController.ResetMovement();
            cameraMotion.ResetDistance();
            motionAnimator.StopWalking();
        }

        // 외부에서 전달한 입력도 키보드와 같은 활성화 규칙을 따릅니다.
        private InputReader ActiveInput
        {
            get
            {
                if (isActiveAndEnabled && inputReader.isActiveAndEnabled)
                {
                    return inputReader;
                }

                return null;
            }
        }

        public void StoreMove(Vector2 moveInput) => ActiveInput?.StoreMove(moveInput);
        public void StoreSprint(bool isHeld) => ActiveInput?.StoreSprint(isHeld);
        public void StoreCrouch(bool isHeld) => ActiveInput?.StoreCrouch(isHeld);
        public void PressJump() => ActiveInput?.PressJump();

        public void ChangeView()
        {
            if (ActiveInput == null)
            {
                return;
            }

            float lookYaw = viewController.LookYaw;
            motionController.FaceView(lookYaw);
            viewController.ChangeView(lookYaw);
            ResetDisplay();
            loopController.StartLoops();
        }

        private void ResetDisplay()
        {
            poseBlender.ResetPose(ReadPose(), !IsFirstView);
        }

        public MovePose ReadPose()
        {
            return poseBlender.ReadPose(crouchController.ModelScale);
        }

        private MoveStep ReadStep()
        {
            return new MoveStep(Time.fixedTimeAsDouble, Time.fixedDeltaTime,
                playerBody.isGrounded, viewController.LookYaw, IsFirstView);
        }

        public void RunMove()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            MoveStep moveStep = ReadStep();
            UpdatePlayer(moveStep);
            poseBlender.StorePose(ReadPose(), moveStep.CurrentTime);
            loopController.FinishTick(ShouldRunMove);
        }

        private void UpdatePlayer(MoveStep moveStep)
        {
            InputState inputState = inputReader.CurrentInput;
            crouchController.UpdateCrouch(inputState, moveStep.WasGrounded);
            motionController.UpdateMovement(inputState, crouchController.IsCrouched, moveStep);
            MotionResult motionResult = motionController.CurrentMotion;
            inputReader.ConsumeJump(motionResult.StartedJump);
            groundController.AdjustGround(motionResult.IsGroundMove);
            cameraMotion.UpdateCamera(crouchController.IsPoseChanged, crouchController.TopShift, motionResult);
            motionAnimator.UpdateAnimation(motionResult, moveStep);
        }

        private void UpdateVisuals()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            poseBlender.UpdatePose(!IsFirstView);
            loopController.FinishFrame(poseBlender.IsBlendDone);
        }
    }
}
