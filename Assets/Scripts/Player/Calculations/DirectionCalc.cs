using UnityEngine;

namespace Player
{
    // 이동 입력과 카메라 방향으로 땅 위에서 가고 싶은 방향을 계산하는 계산 클래스
    public class DirectionCalc
    {
        // 카메라 기준 이동 입력을 땅 위에서 가고 싶은 방향으로 계산한다
        public Vector3 GetWishDirection(Vector2 moveInput, Vector3 cameraForward, Vector3 cameraRight)
        {
            Vector3 groundForward = Vector3.ProjectOnPlane(cameraForward, Vector3.up).normalized;
            Vector3 groundRight = Vector3.ProjectOnPlane(cameraRight, Vector3.up).normalized;
            return groundForward * moveInput.y + groundRight * moveInput.x;
        }
    }
}
