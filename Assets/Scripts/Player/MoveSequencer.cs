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

        private readonly TimeReader timeReader = new TimeReader();
        private readonly InputState inputState = new InputState();
        private readonly MoveInputState moveInputState = new MoveInputState();
        private BodyReader bodyReader;
        private TargetReader targetReader;
        private BodyMovement bodyMovement;
        private BodyRotation bodyRotation;
        private CrouchController crouchController;
        private MotionController motionController;
        private GroundController groundController;
        private ViewController viewController;
        private CameraMotion cameraMotion;
        private MotionAnimator motionAnimator;
        private Vector3 bodyOffset;

        public MoveController MoveController { get; private set; }
        public bool ShouldRunMove => motionController.ShouldRunMove;
        public bool IsFirstView => viewController.IsFirstView;

        private void Awake()
        {
            var characterController = GetComponent<CharacterController>();
            bodyReader = new BodyReader(characterController, bodyTransform);
            bodyMovement = new BodyMovement(characterController);
            bodyRotation = new BodyRotation(transform, turnSettings);
            bodyOffset = bodyTransform.localPosition;

            Vector3 modelScale = bodyReader.ReadBodyScale();
            var sizeCalc = new SizeCalc(bodyReader.ReadHeight(), bodyReader.ReadCenter(),
                bodyReader.ReadRadius(), modelScale, crouchSettings);
            crouchController = new CrouchController(characterController, sizeCalc, solidSettings.SolidLayers, modelScale);
            groundController = new GroundController(bodyReader, bodyMovement, sizeCalc, solidSettings.SolidLayers);
            motionController = new MotionController(groundSettings, airSettings, jumpSettings,
                gravitySettings, crouchSettings, sprintSettings);

            targetReader = new TargetReader(eyeTransform);
            var modelView = new ModelView(bodyRenderer, bodyFollow, bodyTransform);
            viewController = new ViewController(firstCamera, thirdCamera, cameraOrbit, cameraTransform, targetReader, modelView);
            cameraMotion = new CameraMotion(cameraOrbit, eyeTransform, sprintSettings);
            motionAnimator = new MotionAnimator(bodyAnimator, animSettings);

            var loopController = new LoopController(HandleTick, HandleFrame);
            var poseBlender = new PoseBlender(bodyTransform, smoothTarget);
            MoveController = new MoveController(this, inputReader, loopController, poseBlender);
        }

        private void OnEnable()
        {
            MoveController.EnableMove();
        }

        private void OnDisable()
        {
            MoveController.DisableMove();
        }

        public void StoreMove(Vector2 moveInput)
        {
            moveInputState.StoreMoveInput(moveInput);
        }

        public void PressJump()
        {
            double pressTime = timeReader.ReadFixedTime();
            motionController.PressJump(pressTime);
        }

        public void StoreSprint(bool isHeld)
        {
            inputState.StoreSprintHeld(isHeld);
        }

        public void StoreCrouch(bool isHeld)
        {
            inputState.StoreCrouchHeld(isHeld);
        }

        public void ChangeView()
        {
            float lookYaw = viewController.ReadYaw();
            bodyRotation.ApplyYaw(lookYaw);
            viewController.ChangeView(lookYaw);
        }

        public MovePose ReadPose()
        {
            Vector3 bodyPosition = transform.TransformPoint(bodyOffset);
            Quaternion bodyRotation = bodyReader.ReadRotation();
            Vector3 eyePosition = targetReader.ReadPosition();
            return new MovePose(bodyPosition, bodyRotation, crouchController.ModelScale, eyePosition);
        }

        public void RunMove()
        {
            float deltaTime = timeReader.ReadFixedStep();
            double currentTime = timeReader.ReadFixedTime();
            bool isGrounded = bodyReader.IsGrounded();
            Vector3 rootPosition = bodyReader.ReadPosition();
            float currentYaw = bodyReader.ReadYaw();
            float lookYaw = viewController.ReadYaw();

            crouchController.UpdateCrouch(inputState, isGrounded, rootPosition);
            motionController.PrepareMove(moveInputState.MoveInput, inputState.IsSprintHeld, isGrounded,
                crouchController.IsCrouched, crouchController.WaitingStand, lookYaw, currentTime, deltaTime);
            bodyMovement.ApplyMove(motionController.MoveDelta);
            bodyRotation.UpdateTurn(IsFirstView, motionController.WishDirection, currentYaw, lookYaw, deltaTime);

            // 지면 보정으로 이동 속도가 덮이기 전에 실제 이동 결과를 기록합니다.
            motionController.RecordMove(bodyReader.ReadVelocity());
            groundController.AdjustGround(motionController.IsGroundMove);
            cameraMotion.UpdateCamera(crouchController.IsPoseChanged, crouchController.TopShift,
                motionController.IsSprinting, motionController.ActualWalk);
            motionAnimator.UpdateAnimation(motionController.WalkSpeed, motionController.VerticalSpeed, isGrounded, currentTime);
        }

        private void HandleTick()
        {
            MoveController.TickMove();
        }

        private void HandleFrame()
        {
            MoveController.UpdateVisuals();
        }
    }
}
