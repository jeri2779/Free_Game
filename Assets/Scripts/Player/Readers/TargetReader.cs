using UnityEngine;

namespace Player
{
    // 카메라가 따라가는 기준점(CameraTarget)의 월드 위치를 읽어 알려주는 읽기 클래스
    public class TargetReader
    {
        private readonly Transform targetTransform;

        // 위치를 읽어 올 카메라 기준점을 받아 둔다
        public TargetReader(Transform targetTransform)
        {
            this.targetTransform = targetTransform;
        }

        // 카메라 기준점의 지금 위치(월드 좌표)를 돌려준다
        public Vector3 ReadPosition()
        {
            return targetTransform.position;
        }
    }
}
