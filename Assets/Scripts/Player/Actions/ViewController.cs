using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    // 카메라로 연결된 캐릭터를 비춥니다. 캐릭터는 카메라가 있는지 모릅니다.
    // 캐릭터가 준비된 뒤에 연결하려고 캐릭터보다 늦게 켜집니다.
    [DefaultExecutionOrder(1)]
    public sealed class ViewController : MonoBehaviour
    {
        [SerializeField] private MoveSequencer playerMover;
        [SerializeField] private ViewRig viewRig;
        [SerializeField] private SprintSettings sprintSettings;

        private CameraMotion cameraMotion;
        private ViewMode currentView;
        private Dictionary<ViewMode, ViewMode> nextViews;

        private void Awake()
        {
            cameraMotion = new CameraMotion(viewRig.CameraOrbit, sprintSettings);
            var firstView = new FirstViewMode(viewRig);
            var thirdView = new ThirdViewMode(viewRig);
            currentView = thirdView;
            nextViews = new Dictionary<ViewMode, ViewMode>
            {
                { firstView, thirdView },
                { thirdView, firstView }
            };
        }

        private void Start()
        {
            viewRig.FirstGain.ApplyGain(viewRig.FirstCamera);
            viewRig.ThirdGain.ApplyGain(viewRig.ThirdCamera);
        }

        private void OnEnable()
        {
            playerMover.MoveStarted += SendLook;
            playerMover.MoveFinished += cameraMotion.UpdateCamera;
            playerMover.PoseShown += FollowEye;
            currentView.ApplyView();
            currentView.TurnPlayer(playerMover);
            cameraMotion.EnableCamera();
            Vector3 eyePosition = playerMover.ReadEye();
            FollowEye(eyePosition);
        }

        private void OnDisable()
        {
            playerMover.MoveStarted -= SendLook;
            playerMover.MoveFinished -= cameraMotion.UpdateCamera;
            playerMover.PoseShown -= FollowEye;
            playerMover.FollowWalk();
        }

        public void ChangeView()
        {
            // 캐릭터는 다음 이동에서 돌고, 화면은 그 전에 카메라 방향을 보여 줍니다.
            float lookYaw = currentView.LookYaw;
            playerMover.TurnToLook(lookYaw);
            Vector3 eyePosition = playerMover.ReadEye();
            currentView = nextViews[currentView];
            currentView.OpenView(lookYaw, eyePosition);
            currentView.ApplyView();
            currentView.TurnPlayer(playerMover);
            playerMover.ResetDisplay();
        }

        // 마우스만 움직이면 입력 이벤트가 오지 않아 이동할 때마다 카메라 좌우 각도를 새로 건넵니다.
        private void SendLook()
        {
            playerMover.StoreLook(currentView.LookYaw);
        }

        private void FollowEye(Vector3 eyePosition)
        {
            viewRig.SmoothTarget.position = eyePosition;
        }
    }
}
