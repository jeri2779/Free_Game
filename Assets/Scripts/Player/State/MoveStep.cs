using UnityEngine;

namespace Player
{
    // 이동 한 번에 필요한 값을 모두 담습니다. 이동 중에는 바뀌지 않습니다.
    public readonly struct MoveStep
    {
        public InputState Input { get; }
        public Vector3 WishDirection { get; }
        public bool WasGrounded { get; }
        public double CurrentTime { get; }
        public float DeltaTime { get; }

        public MoveStep(InputState inputState, Vector3 wishDirection, bool wasGrounded, double currentTime, float deltaTime)
        {
            Input = inputState;
            WishDirection = wishDirection;
            WasGrounded = wasGrounded;
            CurrentTime = currentTime;
            DeltaTime = deltaTime;
        }
    }
}
