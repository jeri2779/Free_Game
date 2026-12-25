using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

namespace Player
{
    public sealed class FirstViewMode : ViewMode
    {
        private const int FrontPriority = 1;
        private readonly CinemachinePanTilt firstPan;

        public override float LookYaw => firstPan.PanAxis.Value;
        protected override bool FollowsCamera => true;
        protected override int CameraPriority => FrontPriority;
        protected override ShadowCastingMode BodyShadow => ShadowCastingMode.ShadowsOnly;

        public FirstViewMode(ViewRig viewRig) : base(viewRig)
        {
            firstPan = viewRig.FirstCamera.GetComponent<CinemachinePanTilt>();
        }

        public override void OpenView(float lookYaw, Vector3 eyePosition)
        {
            firstPan.PanAxis.Value = lookYaw;
        }

        // 카메라가 보는 쪽을 바로 봅니다.
        public override Quaternion GetRotation(Quaternion currentRotation, Vector3 wishDirection, float deltaTime)
        {
            return Quaternion.Euler(0f, LookYaw, 0f);
        }

        // 1인칭 몸 회전은 BodyFollow가 맡습니다.
        public override void TurnModel(Quaternion bodyRotation)
        {
        }
    }
}
