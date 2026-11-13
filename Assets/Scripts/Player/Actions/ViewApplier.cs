using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Rendering;

namespace Player
{
    // 카메라 우선순위·3인칭 카메라 자리·보이는 몸의 그리기 방식과 시선 따라 돌기를 바꿔 1인칭·3인칭 시점을 적용하는 적용 클래스
    public class ViewApplier
    {
        // 3인칭 카메라(우선순위 0)보다 앞서 화면을 맡게 하는 1인칭 카메라 우선순위
        private const int FrontPriority = 1;
        // 3인칭 카메라(우선순위 0)에게 화면을 넘기는 1인칭 카메라 우선순위
        private const int BackPriority = -1;
        private readonly CinemachineCamera firstCamera;
        private readonly CinemachineCamera thirdCamera;
        private readonly Renderer bodyRenderer;
        private readonly RotationConstraint bodyFollow;
        private readonly Transform bodyTransform;

        // 우선순위를 바꿀 1인칭 카메라, 자리를 알려줄 3인칭 카메라, 숨기거나 보일 몸 그림, 시선을 따라 돌릴 몸 끈과 보이는 몸을 받아 둔다
        public ViewApplier(CinemachineCamera firstCamera, CinemachineCamera thirdCamera, Renderer bodyRenderer, RotationConstraint bodyFollow, Transform bodyTransform)
        {
            this.firstCamera = firstCamera;
            this.thirdCamera = thirdCamera;
            this.bodyRenderer = bodyRenderer;
            this.bodyFollow = bodyFollow;
            this.bodyTransform = bodyTransform;
        }

        // 1인칭 카메라가 화면을 맡게 하고, 몸은 그림자만 남기고 시선 방향을 따라 돌게 한다 (3인칭 자리 값은 쓰지 않는다)
        public void ShowFirstView(Vector3 orbitStart, Quaternion orbitLook)
        {
            firstCamera.Priority = FrontPriority;
            bodyRenderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            bodyFollow.constraintActive = true;
        }

        // 3인칭 카메라에 이어받을 자리를 알려주고, 보이는 몸의 돌린 각도를 되돌린 뒤 3인칭 시작 모습으로 바꾼다
        public void ShowThirdView(Vector3 orbitStart, Quaternion orbitLook)
        {
            thirdCamera.ForceCameraPosition(orbitStart, orbitLook);
            bodyTransform.localRotation = Quaternion.identity;
            ShowStartView();
        }

        // 3인칭 카메라가 화면을 맡게 하고, 몸을 그림자와 함께 다시 보이게 하고, 시선 따라 돌기를 끈다
        public void ShowStartView()
        {
            firstCamera.Priority = BackPriority;
            bodyRenderer.shadowCastingMode = ShadowCastingMode.On;
            bodyFollow.constraintActive = false;
        }
    }
}
