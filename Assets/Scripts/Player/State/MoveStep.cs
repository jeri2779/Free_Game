using UnityEngine;

namespace Player
{
    // 이동 한 번에 필요한 값을 모두 담습니다. 이동 중에는 바뀌지 않습니다.
    public struct MoveStep
    {
        public InputState Input;
        public MotionResult LastMotion;
        public Vector3 WishDirection;
        public bool WasGrounded;
        public double CurrentTime;
        public float DeltaTime;
    }
}
