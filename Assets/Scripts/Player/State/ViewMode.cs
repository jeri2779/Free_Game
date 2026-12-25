using UnityEngine.Rendering;

namespace Player
{
    // 1인칭, 3인칭의 부모입니다. 시점마다 다른 일은 각 클래스가 압니다.
    public abstract class ViewMode
    {
        protected readonly ViewRig viewRig;
        protected readonly MoveSequencer playerMover;

        public abstract float LookYaw { get; }
        protected abstract bool FollowsCamera { get; }
        protected abstract int CameraPriority { get; }
        protected abstract ShadowCastingMode BodyShadow { get; }

        protected ViewMode(ViewRig viewRig, MoveSequencer playerMover)
        {
            this.viewRig = viewRig;
            this.playerMover = playerMover;
        }

        public void ApplyView()
        {
            viewRig.BodyFollow.constraintActive = FollowsCamera;
            viewRig.FirstCamera.Priority = CameraPriority;
            viewRig.BodyRenderer.shadowCastingMode = BodyShadow;
        }

        public abstract void OpenView(float lookYaw);

        // 캐릭터가 시선을 따라갈지, 걷는 쪽을 볼지 정합니다.
        public abstract void TurnPlayer();
    }
}
