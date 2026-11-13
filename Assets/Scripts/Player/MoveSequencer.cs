using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Serialization;

namespace Player
{
    // 입력 알림과 박자 신호가 올 때마다 한 턴씩 읽기 → 계산 → 적용 → 보관 순서로 이동 담당들을 부르는 진행 컴포넌트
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
        private LoopReader loopReader;
        private BodyReader bodyReader;
        private ViewReader viewReader;
        private TargetReader targetReader;
        private RoomReader roomReader;
        private GroundReader groundReader;
        private DirectionCalc directionCalc;
        private JumpBufferCalc jumpBufferCalc;
        private WalkCalc walkCalc;
        private FallCalc fallCalc;
        private DeltaCalc deltaCalc;
        private BeatCalc beatCalc;
        private CrouchCalc crouchCalc;
        private SpeedCalc speedCalc;
        private SizeCalc sizeCalc;
        private CameraCalc cameraCalc;
        private TurnCalc turnCalc;
        private AnimCalc animCalc;
        private SnapCalc snapCalc;
        private ViewCalc viewCalc;
        private LoopCalc loopCalc;
        private BlendCalc blendCalc;
        private MoveApplier moveApplier;
        private BeatApplier beatApplier;
        private SizeApplier sizeApplier;
        private CameraApplier cameraApplier;
        private TurnApplier turnApplier;
        private AnimApplier animApplier;
        private ViewApplier viewApplier;
        private SmoothApplier smoothApplier;
        private VelocityState velocityState;
        private MoveState moveState;
        private JumpBuffer jumpBuffer;
        private KeyState keyState;
        private CrouchState crouchState;
        private CameraState cameraState;
        private AirState airState;
        private ViewState viewState;
        private EyeTrack eyeTrack;
        private Action keepAction;
        private Action stopAction;
        private Func<Vector3, Vector3, bool> readRoomAction;
        private Func<Vector3, Vector3, bool> skipRoomAction;
        private Action<float, Vector3, Vector3, Vector3> applySizeAction;
        private Action<float, Vector3, Vector3, Vector3> keepSizeAction;
        private Action farViewAction;
        private Action nearViewAction;
        private Action keepViewAction;
        private Func<Vector3, RaycastHit> readSweepAction;
        private Func<Vector3, RaycastHit> readLineAction;
        private Func<Vector3, RaycastHit> skipHitAction;
        private Action<Vector3> applyMoveAction;
        private Action<Vector3> keepMoveAction;
        private Action<Vector3> applyEyeAction;
        private Action<Vector3> keepEyeAction;
        private Action<float> applyYawAction;
        private Action<float> keepYawAction;
        private Action<Vector3, Quaternion> showFirstAction;
        private Action<Vector3, Quaternion> showThirdAction;
        private Action<Vector3> tickTrackAction;
        private Action<Vector3> stopTrackAction;
        private Action<Vector3> holdEyeAction;
        private Action<Vector3> finishEyeAction;

        // 읽기·계산·적용·보관 담당들을 준비하고, 카메라 거리 배율 설정을 넣고 평소 거리로 맞추고, 그림 속 이벤트를 끄고, 3인칭 시점으로 시작하고, 카메라 따라가기 대상을 지금 기준점에 맞춘다
        private void Awake()
        {
            var characterController = GetComponent<CharacterController>();
            timeReader = new TimeReader();
            loopReader = new LoopReader();
            bodyReader = new BodyReader(characterController, bodyTransform);
            float bodyRadius = bodyReader.ReadRadius();
            float bodyHeight = bodyReader.ReadHeight();
            Vector3 bodyCenter = bodyReader.ReadCenter();
            viewReader = new ViewReader(cameraTransform);
            targetReader = new TargetReader(eyeTransform);
            directionCalc = new DirectionCalc();
            jumpBufferCalc = new JumpBufferCalc(jumpSettings);
            walkCalc = new WalkCalc(groundSettings, airSettings);
            fallCalc = new FallCalc(jumpSettings, gravitySettings);
            deltaCalc = new DeltaCalc();
            beatCalc = new BeatCalc();
            crouchCalc = new CrouchCalc();
            speedCalc = new SpeedCalc(groundSettings, crouchSettings, sprintSettings);
            sizeCalc = new SizeCalc(bodyHeight, bodyCenter, bodyRadius, bodyReader.ReadBodyScale(), crouchSettings);
            cameraCalc = new CameraCalc(eyeTransform.localPosition);
            turnCalc = new TurnCalc(turnSettings);
            animCalc = new AnimCalc(animSettings);
            snapCalc = new SnapCalc(bodyRadius, bodyReader.ReadStepOffset(), bodyReader.ReadSkinWidth(), bodyReader.ReadSlopeLimit());
            viewCalc = new ViewCalc();
            loopCalc = new LoopCalc(HandleBeat, HandleFrame);
            blendCalc = new BlendCalc();
            roomReader = new RoomReader(bodyRadius, solidSettings.SolidLayers);
            groundReader = new GroundReader(bodyRadius, solidSettings.SolidLayers, snapCalc.GetProbeRange(), snapCalc.GetLineRange());
            moveApplier = new MoveApplier(characterController);
            beatApplier = new BeatApplier(loopReader, loopCalc);
            sizeApplier = new SizeApplier(characterController, bodyTransform);
            cameraApplier = new CameraApplier(cameraOrbit, eyeTransform, sprintSettings.CameraScale);
            turnApplier = new TurnApplier(transform);
            animApplier = new AnimApplier(bodyAnimator);
            viewApplier = new ViewApplier(firstCamera, thirdCamera, bodyRenderer, bodyFollow, bodyTransform);
            smoothApplier = new SmoothApplier(smoothTarget);
            velocityState = new VelocityState();
            moveState = new MoveState();
            jumpBuffer = new JumpBuffer();
            keyState = new KeyState();
            crouchState = new CrouchState();
            cameraState = new CameraState();
            airState = new AirState();
            viewState = new ViewState();
            eyeTrack = new EyeTrack();
            keepAction = beatApplier.KeepBeat;
            stopAction = beatApplier.StopBeat;
            readRoomAction = roomReader.ReadHasRoom;
            skipRoomAction = roomReader.SkipRoom;
            applySizeAction = sizeApplier.ApplySize;
            keepSizeAction = sizeApplier.KeepSize;
            farViewAction = cameraApplier.ShowFarView;
            nearViewAction = cameraApplier.ShowNearView;
            keepViewAction = cameraApplier.KeepView;
            readSweepAction = groundReader.ReadSweepHit;
            readLineAction = groundReader.ReadLineHit;
            skipHitAction = groundReader.SkipGround;
            applyMoveAction = moveApplier.ApplyMove;
            keepMoveAction = moveApplier.KeepMove;
            applyEyeAction = cameraApplier.ApplyEye;
            keepEyeAction = cameraApplier.KeepEye;
            applyYawAction = turnApplier.ApplyYaw;
            keepYawAction = turnApplier.KeepYaw;
            showFirstAction = viewApplier.ShowFirstView;
            showThirdAction = viewApplier.ShowThirdView;
            tickTrackAction = eyeTrack.StoreTickEye;
            stopTrackAction = eyeTrack.StoreStartEye;
            holdEyeAction = smoothApplier.KeepSmooth;
            finishEyeAction = smoothApplier.ApplySmooth;
            cameraApplier.ApplySetup(sprintSettings.CameraTime);
            cameraApplier.ShowNearView();
            animApplier.ApplySetup();
            viewApplier.ShowStartView();
            eyeTrack.StoreStartEye(targetReader.ReadTarget());
            smoothApplier.ApplySmooth(eyeTrack.CurrentEye);
        }

        // [시작 턴] 입력 알림을 연결하고, 공중에서 시작할 수도 있으니 박자 신호를 받기 시작한다
        private void OnEnable()
        {
            inputReader.MoveChanged += HandleMove;
            inputReader.JumpPressed += HandleJump;
            inputReader.SprintChanged += HandleSprint;
            inputReader.CrouchChanged += HandleCrouch;
            inputReader.ViewToggled += HandleView;
            beatApplier.StartBeat();
        }

        // 입력 알림과 박자 신호를 떼어 낸다
        private void OnDisable()
        {
            inputReader.MoveChanged -= HandleMove;
            inputReader.JumpPressed -= HandleJump;
            inputReader.SprintChanged -= HandleSprint;
            inputReader.CrouchChanged -= HandleCrouch;
            inputReader.ViewToggled -= HandleView;
            beatApplier.StopBeat();
        }

        // [이동 턴] 박자 신호를 받기 시작하고 바뀐 이동 입력을 보관한다
        private void HandleMove(Vector2 moveInput)
        {
            beatApplier.StartBeat();
            moveState.StoreMoveInput(moveInput);
        }

        // [점프 턴] 박자 신호를 받기 시작하고 지금 박자 시각을 점프 키 입력 시각으로 보관한다
        private void HandleJump()
        {
            beatApplier.StartBeat();
            jumpBuffer.StorePressTime(timeReader.ReadFixedTime());
        }

        // [질주 키 턴] 박자 신호를 받기 시작하고 질주 키 누름 여부를 보관한다
        private void HandleSprint(bool isHeld)
        {
            beatApplier.StartBeat();
            keyState.StoreSprintHeld(isHeld);
        }

        // [앉기 키 턴] 박자 신호를 받기 시작하고 앉기 키 누름 여부를 보관한다
        private void HandleCrouch(bool isHeld)
        {
            beatApplier.StartBeat();
            keyState.StoreCrouchHeld(isHeld);
        }

        // [시점 턴] 보이는 몸 각도를 몸 전체에 넘기고, 시점을 1인칭↔3인칭으로 바꾸고(3인칭은 지금 시선의 좌우·위아래를 이어받음), 몸이 새 시점 방향을 따르도록 박자 신호를 받기 시작한다
        private void HandleView()
        {
            turnApplier.ApplyYaw(bodyReader.ReadBodyYaw());
            bool isFirstView = viewCalc.GetNextView(viewState.IsFirstView);
            Vector3 viewForward = viewReader.ReadForward();
            viewCalc.GetViewAction(isFirstView, showFirstAction, showThirdAction)(viewCalc.GetOrbitStart(targetReader.ReadTarget(), viewForward), viewCalc.GetOrbitLook(viewForward));
            viewState.StoreFirstView(isFirstView);
            beatApplier.StartBeat();
        }

        // [박자 턴] 읽기 → 자세·속도 계산 → 이동 계산 → 크기·이동·몸 돌리기 적용 → 박자 유지·해제 → 땅 붙이기 → 카메라·애니메이션 → 보관 → 화면 보간용 기준점 기록 순서로 한 박자를 처리한다
        private void HandleBeat()
        {
            float deltaTime = timeReader.ReadDeltaTime();
            double currentTime = timeReader.ReadFixedTime();
            bool isGrounded = bodyReader.ReadIsGrounded();
            Vector3 bodyPosition = bodyReader.ReadPosition();
            float currentYaw = bodyReader.ReadYaw();
            Vector2 moveInput = moveState.MoveInput;
            bool wasCrouched = crouchState.IsCrouched;
            bool isWantCrouch = crouchCalc.CheckWantCrouch(keyState.IsCrouchHeld, keyState.IsSprintHeld);
            Vector3 standShift = sizeCalc.GetStandShift(isGrounded);
            Func<Vector3, Vector3, bool> roomAction = crouchCalc.GetRoomAction(crouchCalc.CheckWantStand(wasCrouched, isWantCrouch), readRoomAction, skipRoomAction);
            bool hasRoom = roomAction(sizeCalc.GetStandBottom(bodyPosition, standShift), sizeCalc.GetStandTop(bodyPosition, standShift));
            bool isCrouched = crouchCalc.CheckCrouch(isWantCrouch, wasCrouched, hasRoom);
            bool isSprinting = speedCalc.CheckSprint(keyState.IsSprintHeld, moveInput, isCrouched);
            float targetSpeed = speedCalc.GetTargetSpeed(isSprinting, isCrouched, velocityState.WalkSpeed, deltaTime);
            bool isJumpStarting = jumpBufferCalc.CheckJumpStart(isGrounded, jumpBuffer.LastPressTime, currentTime);
            Vector3 wishDirection = directionCalc.GetWishDirection(moveInput, viewReader.ReadForward(), viewReader.ReadRight());
            bool isGroundMove = walkCalc.CheckGroundMove(isGrounded, isJumpStarting);
            Vector3 walkVelocity = walkCalc.GetWalkVelocity(velocityState.WalkVelocity, velocityState.WalkSpeed, wishDirection, isGroundMove, targetSpeed, deltaTime);
            float fallVelocity = fallCalc.GetFallVelocity(velocityState.FallVelocity, isGroundMove, isJumpStarting, deltaTime);
            bool keepBeat = beatCalc.CheckKeepBeat(moveInput, walkVelocity, isGroundMove, crouchCalc.CheckWantStand(isCrouched, isWantCrouch));
            float bodyHeight = sizeCalc.GetHeight(isCrouched);
            bool isPoseChanged = crouchCalc.CheckPoseChange(isCrouched, wasCrouched);
            sizeCalc.GetSizeAction(isPoseChanged, applySizeAction, keepSizeAction)(bodyHeight, sizeCalc.GetCenter(bodyHeight), sizeCalc.GetBodyScale(bodyHeight), sizeCalc.GetPoseShift(isCrouched, standShift));
            moveApplier.ApplyMove(deltaCalc.GetMoveDelta(walkVelocity, fallVelocity, deltaTime));
            bool isFirstView = viewState.IsFirstView;
            turnCalc.GetYawAction(turnCalc.CheckTurn(isFirstView, wishDirection), applyYawAction, keepYawAction)(turnCalc.GetBodyYaw(isFirstView, viewReader.ReadYaw(), turnCalc.GetNextYaw(currentYaw, turnCalc.GetTargetYaw(wishDirection), deltaTime)));
            beatCalc.GetBeatAction(keepBeat, keepAction, stopAction)();
            Vector3 actualWalk = walkCalc.GetActualWalk(bodyReader.ReadVelocity());
            bool isProbing = snapCalc.CheckProbe(isGroundMove, bodyReader.ReadIsGrounded());
            Vector3 footCenter = sizeCalc.GetFootCenter(bodyReader.ReadPosition());
            RaycastHit sweepHit = snapCalc.GetProbeAction(isProbing, readSweepAction, skipHitAction)(footCenter);
            bool isSweepWalkable = snapCalc.CheckWalkable(sweepHit);
            RaycastHit lineHit = snapCalc.GetProbeAction(snapCalc.CheckLineProbe(isProbing, isSweepWalkable), readLineAction, skipHitAction)(footCenter);
            bool isLineWalkable = snapCalc.CheckWalkable(lineHit);
            snapCalc.GetSnapAction(snapCalc.CheckSnap(isSweepWalkable, isLineWalkable), applyMoveAction, keepMoveAction)(snapCalc.GetSnapDelta(isSweepWalkable, sweepHit, lineHit));
            cameraCalc.GetEyeAction(isPoseChanged, applyEyeAction, keepEyeAction)(cameraCalc.GetEyePosition(sizeCalc.GetTopShift(bodyHeight)));
            bool isFarView = cameraCalc.CheckFarView(isSprinting, actualWalk);
            cameraCalc.GetCameraAction(isFarView, cameraState.IsFarView, farViewAction, nearViewAction, keepViewAction)();
            float blendSpeed = animCalc.GetBlendSpeed(actualWalk);
            double groundTime = animCalc.GetGroundTime(isGrounded, currentTime, airState.LastGroundTime);
            animApplier.ApplyAnimation(blendSpeed, animCalc.GetMotionScale(blendSpeed), animCalc.CheckRising(fallVelocity), isGrounded, animCalc.CheckFreeFall(currentTime, groundTime));
            velocityState.StoreVelocity(actualWalk, blendSpeed, fallVelocity);
            jumpBuffer.StorePressTime(jumpBufferCalc.GetNextPressTime(isJumpStarting, jumpBuffer.LastPressTime));
            crouchState.StoreCrouched(isCrouched);
            cameraState.StoreFarView(isFarView);
            airState.StoreGroundTime(groundTime);
            Vector3 eyePosition = targetReader.ReadTarget();
            blendCalc.GetTrackAction(keepBeat, tickTrackAction, stopTrackAction)(eyePosition);
            blendCalc.GetFinishAction(keepBeat, holdEyeAction, finishEyeAction)(eyePosition);
        }

        // [화면 턴] 마지막 두 박자 사이에서 지금 화면 시각만큼 섞은 카메라 기준점 위치를 카메라 따라가기 대상에 적용한다
        private void HandleFrame()
        {
            float blendRate = blendCalc.GetBlendRate(timeReader.ReadFrameTime(), timeReader.ReadFixedTime(), timeReader.ReadDeltaTime());
            smoothApplier.ApplySmooth(blendCalc.GetBlendEye(eyeTrack.PreviousEye, eyeTrack.CurrentEye, blendRate));
        }
    }
}
