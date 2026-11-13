using UnityEngine;

namespace Player
{
    // 두 박자 사이를 섞은 위치를 카메라가 따라가는 대상(SmoothTarget)에 적용하는 적용 클래스
    public class SmoothApplier
    {
        private readonly Transform smoothTarget;

        // 카메라가 따라갈 부드러운 기준점을 받아 둔다
        public SmoothApplier(Transform smoothTarget)
        {
            this.smoothTarget = smoothTarget;
        }

        // 계산된 위치를 카메라가 따라가는 기준점에 적용한다
        public void ApplySmooth(Vector3 smoothPosition)
        {
            smoothTarget.position = smoothPosition;
        }

        // 박자를 계속 받는 동안에는 화면 턴이 위치를 맡으므로 그대로 둔다
        public void KeepSmooth(Vector3 smoothPosition)
        {
        }
    }
}
