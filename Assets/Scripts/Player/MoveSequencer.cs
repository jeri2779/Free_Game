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

        private TimeReader timeReader;
        private BodyReader bodyReader;
        private ViewReader viewReader;
        private TargetReader targetReader;
        private DirectionCalc directionCalc;
        private JumpBufferCalc jumpBufferCalc;
        private MoveCalculator moveCalculator;
        private JumpFallCalc jumpFallCalc;
        private MoveDeltaCalc moveDeltaCalc;
        private TickCalc tickCalc;
        private CrouchCalc crouchCalc;
        private SpeedCalc speedCalc;
        private SizeCalc sizeCalc;
        private CameraCalc cameraCalc;
        private TurnCalc turnCalc;
        private AnimCalc animCalc;
        private SnapCalc snapCalc;
        private ViewCalc viewCalc;
        private BodyMovement bodyMovement;
        private CameraMotion cameraMotion;
        private BodyRotation bodyRotation;
        private MotionAnimator motionAnimator;
        private BodySize bodySize;
        private StandRoomReader standRoomReader;
        private GroundReader groundReader;
        private ViewController viewController;
        private ModelView modelView;
        private VelocityState velocityState;
        private MoveInputState moveInputState;
        private JumpBuffer jumpBuffer;
        private InputState inputState;
        private CrouchState crouchState;
        private DistanceState distanceState;
        private GroundState groundState;
        private ViewState viewState;
        private Vector3 modelScale;
        private Vector3 bodyOffset;

        public MoveController MoveController { get; private set; }
        public bool ShouldRunMove { get; private set; }
        public bool IsFirstView => viewState.IsFirstView;

        private void Awake()
        {
            var characterController = GetComponent<CharacterController>();
            var firstPan = firstCamera.GetComponent<CinemachinePanTilt>();
            timeReader = new TimeReader();
            bodyReader = new BodyReader(characterController, bodyTransform);
            float bodyRadius = bodyReader.ReadRadius();
            float bodyHeight = bodyReader.ReadHeight();
            Vector3 bodyCenter = bodyReader.ReadCenter();
            modelScale = bodyReader.ReadBodyScale();
            bodyOffset = bodyTransform.localPosition;
            float stepOffset = bodyReader.ReadStepOffset();
            float skinWidth = bodyReader.ReadSkinWidth();
            float slopeLimit = bodyReader.ReadSlopeLimit();
            viewReader = new ViewReader(cameraTransform, cameraOrbit, firstPan);
            targetReader = new TargetReader(eyeTransform);
            directionCalc = new DirectionCalc();
            jumpBufferCalc = new JumpBufferCalc(jumpSettings);
            moveCalculator = new MoveCalculator(groundSettings, airSettings);
            jumpFallCalc = new JumpFallCalc(jumpSettings, gravitySettings);
            moveDeltaCalc = new MoveDeltaCalc();
            tickCalc = new TickCalc();
            crouchCalc = new CrouchCalc();
            speedCalc = new SpeedCalc(groundSettings, crouchSettings, sprintSettings);
            sizeCalc = new SizeCalc(bodyHeight, bodyCenter, bodyRadius, modelScale, crouchSettings);
            cameraCalc = new CameraCalc(eyeTransform.localPosition);
            turnCalc = new TurnCalc(turnSettings);
            animCalc = new AnimCalc(animSettings);
            snapCalc = new SnapCalc(bodyRadius, stepOffset, skinWidth, slopeLimit);
            viewCalc = new ViewCalc();
            standRoomReader = new StandRoomReader(bodyRadius, solidSettings.SolidLayers);
            float sphereDistance = snapCalc.GetProbeRange();
            float rayDistance = snapCalc.GetLineRange();
            groundReader = new GroundReader(bodyRadius, solidSettings.SolidLayers, sphereDistance, rayDistance);
            bodyMovement = new BodyMovement(characterController);
            bodySize = new BodySize(characterController);
            cameraMotion = new CameraMotion(cameraOrbit, eyeTransform, sprintSettings.CameraScale);
            bodyRotation = new BodyRotation(transform);
            motionAnimator = new MotionAnimator(bodyAnimator);
            viewController = new ViewController(firstCamera, thirdCamera, cameraOrbit, firstPan);
            modelView = new ModelView(bodyRenderer, bodyFollow, bodyTransform);
            velocityState = new VelocityState();
            moveInputState = new MoveInputState();
            jumpBuffer = new JumpBuffer();
            inputState = new InputState();
            crouchState = new CrouchState();
            distanceState = new DistanceState();
            groundState = new GroundState();
            viewState = new ViewState();
            cameraMotion.ApplySetup(sprintSettings.CameraTime);
            cameraMotion.ResetDistance();
            motionAnimator.ApplySetup();
            viewController.ShowStartView();
            modelView.ApplyView(false);
            var loopReader = new LoopReader();
            var loopCalc = new LoopCalc(HandleTick, HandleFrame);
            var loopController = new LoopController(loopReader, loopCalc);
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
            jumpBuffer.StorePressTime(pressTime);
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
            float lookYaw = viewReader.ReadLookYaw(viewState.IsFirstView);
            bodyRotation.ApplyYaw(lookYaw);
            bool isFirstView = viewCalc.GetNextView(viewState.IsFirstView);
            ApplyView(isFirstView, lookYaw);
            modelView.ApplyView(isFirstView);
            viewState.StoreFirstView(isFirstView);
        }

        public MovePose ReadPose()
        {
            Vector3 bodyPosition = transform.TransformPoint(bodyOffset);
            Quaternion bodyRotation = bodyReader.ReadRotation();
            Vector3 eyePosition = targetReader.ReadPosition();
            return new MovePose(bodyPosition, bodyRotation, modelScale, eyePosition);
        }

        public void RunMove()
        {
            float deltaTime = timeReader.ReadFixedStep();
            double currentTime = timeReader.ReadFixedTime();
            bool isGrounded = bodyReader.IsGrounded();
            Vector3 rootPosition = bodyReader.ReadPosition();
            float currentYaw = bodyReader.ReadYaw();
            Vector2 moveInput = moveInputState.MoveInput;
            bool wasCrouched = crouchState.IsCrouched;
            bool wantsCrouch = crouchCalc.WantsCrouch(inputState.IsCrouchHeld, inputState.IsSprintHeld);
            Vector3 standShift = sizeCalc.GetStandShift(isGrounded);
            bool wantsStand = crouchCalc.WantsStand(wasCrouched, wantsCrouch);
            Vector3 standBottom = sizeCalc.GetStandBottom(rootPosition, standShift);
            Vector3 standTop = sizeCalc.GetStandTop(rootPosition, standShift);
            bool hasRoom = standRoomReader.HasStandRoom(wantsStand, standBottom, standTop);
            bool isCrouched = crouchCalc.IsCrouched(wantsCrouch, wasCrouched, hasRoom);
            bool isSprinting = speedCalc.IsSprinting(inputState.IsSprintHeld, moveInput, isCrouched);
            float targetSpeed = speedCalc.GetTargetSpeed(isSprinting, isCrouched, velocityState.WalkSpeed, deltaTime);
            bool isJumpStarting = jumpBufferCalc.CanStartJump(isGrounded, jumpBuffer.LastPressTime, currentTime);
            bool isFirstView = viewState.IsFirstView;
            float lookYaw = viewReader.ReadLookYaw(isFirstView);
            Vector3 wishDirection = directionCalc.GetDirection(moveInput, lookYaw);
            bool isGroundMove = moveCalculator.CheckGroundMove(isGrounded, isJumpStarting);
            Vector3 walkVelocity = moveCalculator.GetWalkVelocity(velocityState.WalkVelocity, velocityState.WalkSpeed, wishDirection, isGroundMove, targetSpeed, deltaTime);
            float verticalSpeed = jumpFallCalc.GetFallVelocity(velocityState.VerticalSpeed, isGroundMove, isJumpStarting, deltaTime);
            bool waitingStand = crouchCalc.WantsStand(isCrouched, wantsCrouch);
            ShouldRunMove = tickCalc.ShouldRunMove(moveInput, walkVelocity, isGroundMove, waitingStand);
            float bodyHeight = sizeCalc.GetHeight(isCrouched);
            bool isPoseChanged = crouchCalc.HasPoseChanged(isCrouched, wasCrouched);
            Vector3 bodyCenter = sizeCalc.GetCenter(bodyHeight);
            modelScale = sizeCalc.GetBodyScale(bodyHeight);
            Vector3 poseShift = sizeCalc.GetPoseShift(isCrouched, standShift);
            bodySize.ApplySize(isPoseChanged, bodyHeight, bodyCenter, poseShift);
            Vector3 moveDelta = moveDeltaCalc.GetMoveDelta(walkVelocity, verticalSpeed, deltaTime);
            bodyMovement.ApplyMove(moveDelta);
            bool shouldTurn = turnCalc.ShouldTurn(isFirstView, wishDirection);
            float targetYaw = turnCalc.GetTargetYaw(wishDirection);
            float nextYaw = turnCalc.GetNextYaw(currentYaw, targetYaw, deltaTime);
            float bodyYaw = turnCalc.GetBodyYaw(isFirstView, lookYaw, nextYaw);
            bodyRotation.ApplyTurn(shouldTurn, bodyYaw);
            Vector3 actualVelocity = bodyReader.ReadVelocity();
            Vector3 actualWalk = moveCalculator.GetActualWalk(actualVelocity);
            bool isStillGrounded = bodyReader.IsGrounded();
            bool isProbing = snapCalc.ShouldProbe(isGroundMove, isStillGrounded);
            Vector3 movedPosition = bodyReader.ReadPosition();
            Vector3 footCenter = sizeCalc.GetFootCenter(movedPosition);
            RaycastHit sphereHit = groundReader.ReadSphereHit(isProbing, footCenter);
            bool isSweepWalkable = snapCalc.IsWalkable(sphereHit);
            bool needsLine = snapCalc.ShouldRaycast(isProbing, isSweepWalkable);
            RaycastHit rayHit = groundReader.ReadRayHit(needsLine, footCenter);
            bool isLineWalkable = snapCalc.IsWalkable(rayHit);
            bool shouldSnap = snapCalc.ShouldSnap(isSweepWalkable, isLineWalkable);
            Vector3 snapDelta = snapCalc.GetSnapDelta(isSweepWalkable, sphereHit, rayHit);
            bodyMovement.ApplySnap(shouldSnap, snapDelta);
            Vector3 topShift = sizeCalc.GetTopShift(bodyHeight);
            Vector3 eyePosition = cameraCalc.GetEyePosition(topShift);
            cameraMotion.ApplyEye(isPoseChanged, eyePosition);
            bool useFarDistance = cameraCalc.UseFarDistance(isSprinting, actualWalk);
            cameraMotion.ApplyRange(useFarDistance, distanceState.UseFarDistance);
            float moveSpeed = animCalc.GetMoveSpeed(actualWalk);
            double groundTime = animCalc.GetGroundTime(isGrounded, currentTime, groundState.LastGroundTime);
            float playRate = animCalc.GetPlayRate(moveSpeed);
            bool isRising = animCalc.IsRising(verticalSpeed);
            bool isFreeFall = animCalc.IsFreeFalling(currentTime, groundTime);
            motionAnimator.ApplyAnimation(moveSpeed, playRate, isRising, isGrounded, isFreeFall);
            velocityState.StoreVelocity(actualWalk, moveSpeed, verticalSpeed);
            double pressTime = jumpBufferCalc.GetNextPressTime(isJumpStarting, jumpBuffer.LastPressTime);
            jumpBuffer.StorePressTime(pressTime);
            crouchState.StoreCrouched(isCrouched);
            distanceState.StoreDistance(useFarDistance);
            groundState.StoreGroundTime(groundTime);
        }

        // 시점에 필요한 값만 읽어 해당 카메라에 전달합니다.
        private void ApplyView(bool isFirstView, float lookYaw)
        {
            if (isFirstView)
            {
                viewController.ShowFirstView(lookYaw);
                return;
            }

            Vector3 viewForward = viewReader.ReadForward();
            Vector3 targetPosition = targetReader.ReadPosition();
            Vector3 orbitStart = viewCalc.GetOrbitStart(targetPosition, viewForward);
            Quaternion orbitLook = viewCalc.GetOrbitLook(viewForward);
            viewController.ShowThirdView(orbitStart, orbitLook, lookYaw);
            modelView.ResetRotation();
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
