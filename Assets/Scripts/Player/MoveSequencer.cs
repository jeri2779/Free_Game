using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Serialization;

namespace Player
{
    // 씬 참조를 준비하고 고정 간격의 이동 계산을 수행합니다.
    [RequireComponent(typeof(CharacterController))]
    public class MoveSequencer : MonoBehaviour
    {
        [SerializeField] private GroundSettings groundSettings;
        [SerializeField] private AirSettings airSettings;
        [SerializeField] private JumpSettings jumpSettings;
        [SerializeField] private GravitySettings gravitySettings;
        [SerializeField] private SprintSettings sprintSettings;
        [SerializeField] private CrouchSettings crouchSettings;
        [SerializeField] private TurnSettings turnSettings;
        [SerializeField] private AnimSettings animSettings;
        [SerializeField] private SolidSettings solidSettings;
        [FormerlySerializedAs("playerInputReader")] [SerializeField] private InputReader inputReader;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform bodyTransform;
        [SerializeField] private CinemachineOrbitalFollow cameraOrbit;
        [SerializeField] private Animator bodyAnimator;
        [SerializeField] private CinemachineCamera firstCamera;
        [SerializeField] private CinemachineCamera thirdCamera;
        [SerializeField] private Renderer bodyRenderer;
        [SerializeField] private RotationConstraint bodyFollow;
        [SerializeField] private Transform smoothTarget;
        [SerializeField] private Transform eyeTransform;

        private readonly InputState inputState = new InputState();
        private LoopController loopController;
        private CrouchController crouchController;
        private MotionController motionController;
        private GroundController groundController;
        private ViewController viewController;
        private CameraMotion cameraMotion;
        private MotionAnimator motionAnimator;
        private PoseBlender poseBlender;

        public bool IsFirstView => viewController.IsFirstView;
        public bool ShouldRunMove => motionController.NeedsMovement || crouchController.WaitingStand;

        private void Awake()
        {
            var playerBody = GetComponent<CharacterController>();
            var sizeCalc = new SizeCalc(playerBody, bodyTransform.localScale, crouchSettings);
            crouchController = new CrouchController(playerBody, sizeCalc, solidSettings.SolidLayers);
            groundController = new GroundController(playerBody, sizeCalc, solidSettings.SolidLayers);

            var moveCalc = new MoveCalculator(groundSettings, airSettings, crouchSettings, sprintSettings);
            var jumpCalc = new JumpFallCalc(jumpSettings, gravitySettings);
            motionController = new MotionController(playerBody, moveCalc, jumpCalc, turnSettings);

            viewController = new ViewController(firstCamera, thirdCamera, cameraOrbit, cameraTransform, eyeTransform);
            cameraMotion = new CameraMotion(cameraOrbit, eyeTransform, sprintSettings);
            motionAnimator = new MotionAnimator(bodyAnimator, animSettings);
            poseBlender = new PoseBlender(transform, bodyTransform, eyeTransform, smoothTarget);
            loopController = new LoopController(TickMove, UpdateVisuals);
        }

        private void OnEnable()
        {
            inputReader.MoveChanged += StoreMove;
            inputReader.SprintChanged += StoreSprint;
            inputReader.CrouchChanged += StoreCrouch;
            inputReader.JumpPressed += PressJump;
            inputReader.ViewToggled += ChangeView;
            viewController.ApplyModel(bodyRenderer, bodyFollow);
            ResetDisplay();
            loopController.StartLoops();
        }

        private void OnDisable()
        {
            inputReader.MoveChanged -= StoreMove;
            inputReader.SprintChanged -= StoreSprint;
            inputReader.CrouchChanged -= StoreCrouch;
            inputReader.JumpPressed -= PressJump;
            inputReader.ViewToggled -= ChangeView;
            loopController.StopLoops();
        }

        public void StoreMove(Vector2 moveInput)
        {
            inputState.MoveInput = moveInput;
            loopController.StartLoops();
        }

        public void StoreSprint(bool isHeld)
        {
            inputState.IsSprintHeld = isHeld;
            loopController.StartLoops();
        }

        public void StoreCrouch(bool isHeld)
        {
            inputState.IsCrouchHeld = isHeld;
            loopController.StartLoops();
        }

        public void PressJump()
        {
            inputState.JumpTime = Time.fixedTimeAsDouble;
            loopController.StartLoops();
        }

        public void ChangeView()
        {
            motionController.FaceView(viewController.LookYaw);
            viewController.ChangeView(bodyTransform);
            viewController.ApplyModel(bodyRenderer, bodyFollow);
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

        public void RunMove()
        {
            bool wasGrounded = motionController.IsGrounded;
            crouchController.UpdateCrouch(inputState, wasGrounded);
            motionController.UpdateMovement(inputState, crouchController.IsCrouched, wasGrounded, viewController);
            groundController.AdjustGround(motionController.IsGroundMove);
            cameraMotion.UpdateCamera(crouchController, motionController);
            motionAnimator.UpdateAnimation(motionController, wasGrounded);
        }

        private void TickMove()
        {
            RunMove();
            poseBlender.StorePose(ReadPose());
            loopController.FinishTick(ShouldRunMove);
        }

        private void UpdateVisuals()
        {
            poseBlender.UpdatePose(!IsFirstView);
            loopController.FinishFrame(poseBlender.IsBlendDone);
        }
    }
}
