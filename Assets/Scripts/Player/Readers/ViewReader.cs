using UnityEngine;

namespace Player
{
    // 카메라가 바라보는 앞쪽·오른쪽 방향과 좌우 각도를 읽어 알려주는 읽기 클래스
    public class ViewReader
    {
        private readonly Transform cameraTransform;

        // 방향을 읽어 올 카메라를 받아 둔다
        public ViewReader(Transform cameraTransform)
        {
            this.cameraTransform = cameraTransform;
        }

        // 카메라 앞쪽 방향을 돌려준다
        public Vector3 ReadForward()
        {
            return cameraTransform.forward;
        }

        // 카메라 오른쪽 방향을 돌려준다
        public Vector3 ReadRight()
        {
            return cameraTransform.right;
        }

        // 카메라가 바라보는 좌우 각도(도)를 돌려준다
        public float ReadYaw()
        {
            return cameraTransform.eulerAngles.y;
        }
    }
}
