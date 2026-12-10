using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Rendering;

namespace Player
{
    // 시점에 따라 모델 표시와 카메라 회전 추종을 적용합니다.
    public class ModelView
    {
        private readonly Renderer bodyRenderer;
        private readonly RotationConstraint bodyFollow;
        private readonly Transform bodyTransform;

        public ModelView(Renderer bodyRenderer, RotationConstraint bodyFollow, Transform bodyTransform)
        {
            this.bodyRenderer = bodyRenderer;
            this.bodyFollow = bodyFollow;
            this.bodyTransform = bodyTransform;
        }

        public void ApplyView(bool isFirstView)
        {
            bodyRenderer.shadowCastingMode = isFirstView ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
            bodyFollow.constraintActive = isFirstView;
        }

        public void ResetRotation()
        {
            bodyTransform.localRotation = Quaternion.identity;
        }
    }
}
