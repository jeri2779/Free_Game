using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    // 1인칭, 3인칭은 여기서만 바꿉니다.
    public sealed class ViewController
    {
        private readonly ViewRig viewRig;
        private readonly Dictionary<ViewMode, ViewMode> nextViews;

        public ViewMode CurrentView { get; private set; }

        public ViewController(ViewRig viewRig, TurnSettings turnSettings)
        {
            this.viewRig = viewRig;
            var firstView = new FirstViewMode(viewRig);
            var thirdView = new ThirdViewMode(viewRig, turnSettings);
            CurrentView = thirdView;
            nextViews = new Dictionary<ViewMode, ViewMode>
            {
                { firstView, thirdView },
                { thirdView, firstView }
            };
        }

        public void StartView()
        {
            viewRig.FirstGain.ApplyGain(viewRig.FirstCamera);
            viewRig.ThirdGain.ApplyGain(viewRig.ThirdCamera);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void ChangeView(float lookYaw, Vector3 eyePosition)
        {
            CurrentView = nextViews[CurrentView];
            CurrentView.OpenView(lookYaw, eyePosition);
            CurrentView.ApplyView();
        }
    }
}
