using UnityEngine;

namespace Player
{
    // 이동 입력과 카메라 방향으로 땅 위에서 가고 싶은 방향을 계산하는 계산 클래스
    public class DirectionCalc
    {
        // 계산용 좌우 각도에서 앞·오른쪽 방향을 구해 이동 입력을 변환합니다.
        public Vector3 GetDirection(Vector2 moveInput, float lookYaw)
        {
            Quaternion lookRotation = Quaternion.AngleAxis(lookYaw, Vector3.up);
            Vector3 cameraForward = lookRotation * Vector3.forward;
            Vector3 cameraRight = lookRotation * Vector3.right;
            Vector3 forwardPlane = Vector3.ProjectOnPlane(cameraForward, Vector3.up);
            Vector3 rightPlane = Vector3.ProjectOnPlane(cameraRight, Vector3.up);
            Vector3 groundForward = forwardPlane.normalized;
            Vector3 groundRight = rightPlane.normalized;
            return groundForward * moveInput.y + groundRight * moveInput.x;
        }
    }
}
