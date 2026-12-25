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
        [SerializeField] private InputReader inputReader;
        [SerializeField] private Animator bodyAnimator;

        private CharacterController playerBody;
        private LoopController loopController;
        private CrouchController crouchController;
        private MotionController motionController;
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
            var groundController = new GroundController(playerBody, sizeCalc, solidSettings.SolidLayers);
            motionController = new MotionController(playerBody, groundController, motionSettings);

            viewController = new ViewController(viewRig);
            cameraMotion = new CameraMotion(viewRig.CameraOrbit, viewRig.EyeTransform, motionSettings.SprintSettings);
            motionAnimator = new MotionAnimator(bodyAnimator, animSettings);
            poseBlender = new PoseBlender(transform, viewRig);
            loopController = new LoopController(RunMove, UpdateVisuals);
        }

        private void Start()
        {
            viewController.StartView();
        }

        private void OnEnable()
        {
            viewController.ApplyView();
            cameraMotion.EnableCamera();
            motionAnimator.EnableAnimation();
            ResetDisplay(transform.rotation);
            inputReader.ConnectInput(loopController.StartLoops, ChangeView);
            loopController.EnableLoop();
        }

        private void OnDisable()
        {
            inputReader.DisconnectInput();
            loopController.DisableLoop();
            motionController.ResetMovement();
            cameraMotion.ResetDistance();
            motionAnimator.StopWalking();
        }

        public void SetInputEnabled(bool isEnabled) => inputReader.SetInputEnabled(isEnabled);
        public void StoreMove(Vector2 moveInput) => inputReader.StoreMove(moveInput);
        public void StoreSprint(bool isHeld) => inputReader.StoreSprint(isHeld);
        public void StoreCrouch(bool isHeld) => inputReader.StoreCrouch(isHeld);
        public void PressJump() => inputReader.PressJump();

        public void ChangeView()
        {
            if (!inputReader.IsListening)
            {
                return;
            }

            float lookYaw = viewController.LookYaw;
            motionController.StoreView(lookYaw);
            viewController.ChangeView(lookYaw);

            // 캐릭터는 다음 이동에서 돌고, 화면은 그 전에 카메라 방향을 보여 줍니다.
            Quaternion lookRotation = Quaternion.Euler(0f, lookYaw, 0f);
            ResetDisplay(lookRotation);
            loopController.StartLoops();
        }

        private void ResetDisplay(Quaternion bodyRotation)
        {
            MovePose movePose = ReadPose(bodyRotation);
            poseBlender.ResetPose(movePose, !IsFirstView);
        }

        public MovePose ReadPose(Quaternion bodyRotation)
        {
            return poseBlender.ReadPose(crouchController.ModelScale, bodyRotation);
        }

        private MoveStep ReadStep()
        {
            return new MoveStep(Time.fixedTimeAsDouble, Time.fixedDeltaTime, playerBody.isGrounded);
        }

        // 마우스만 움직이면 입력 이벤트가 오지 않아 이동할 때마다 카메라 좌우 각도를 새로 읽습니다.
        private InputState ReadInput()
        {
            InputState currentInput = inputReader.CurrentInput;
            float lookYaw = viewController.LookYaw;
            return currentInput.WithLook(lookYaw, IsFirstView);
        }

        public void RunMove()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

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
            InputState inputState = ReadInput();
            bool wantsCrouch = StateCalc.WantsCrouch(inputState);
            crouchController.UpdateWaiting(wantsCrouch, moveStep.WasGrounded);
            MoveState moveState = ReadState(inputState, wantsCrouch, moveStep);

            crouchController.UpdateCrouch(moveState.IsCrouched);
            motionController.UpdateMovement(inputState, moveState, moveStep);
        }

        // 접지 상태와 이동 모드는 여기서만 정하고 뒤에서는 결과만 읽습니다.
        private MoveState ReadState(InputState inputState, bool wantsCrouch, MoveStep moveStep)
        {
            bool startsJump = motionController.CanJump(inputState, moveStep);
            bool isGroundMove = moveStep.WasGrounded && !startsJump;
            MoveMode moveMode = StateCalc.GetMode(inputState, wantsCrouch, crouchController.WaitingStand, isGroundMove);
            return new MoveState(moveMode, startsJump, isGroundMove);
        }

        private void UpdateDisplay(MotionResult motionResult, MoveStep moveStep)
        {
            cameraMotion.UpdateCamera(
                crouchController.IsPoseChanged,
                crouchController.TopShift,
                motionResult);
            motionAnimator.UpdateAnimation(motionResult, moveStep);
        }

        private void StorePose(double currentTime)
        {
            MovePose movePose = ReadPose(transform.rotation);
            poseBlender.StorePose(movePose, currentTime);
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
