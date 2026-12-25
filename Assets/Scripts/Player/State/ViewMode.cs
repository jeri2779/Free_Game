using UnityEngine;
using UnityEngine.Rendering;

namespace Player
{
    // 1인칭, 3인칭의 부모입니다. 시점마다 다른 일은 각 클래스가 압니다.
    public abstract class ViewMode
    {
        protected readonly ViewRig viewRig;

        public abstract float LookYaw { get; }
        protected abstract bool FollowsCamera { get; }
        protected abstract int CameraPriority { get; }
        protected abstract ShadowCastingMode BodyShadow { get; }

        protected ViewMode(ViewRig viewRig)
        {
            this.viewRig = viewRig;
        }

        public void ApplyView()
        {
            viewRig.BodyFollow.constraintActive = FollowsCamera;
            viewRig.FirstCamera.Priority = CameraPriority;
            viewRig.BodyRenderer.shadowCastingMode = BodyShadow;
        }

        public abstract void OpenView(float lookYaw, Vector3 eyePosition);

        // 캐릭터가 볼 방향입니다.
        public abstract Quaternion GetRotation(Quaternion currentRotation, Vector3 wishDirection, float deltaTime);

        public abstract void TurnModel(Quaternion bodyRotation);
    }
}
