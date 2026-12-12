using UnityEngine;

namespace Player
{
    // 이동 입력과 아직 사용하지 않은 점프 입력을 플레이어별로 보관합니다.
    public sealed class InputState
    {
        public Vector2 MoveInput { get; set; }
        public bool IsSprintHeld { get; set; }
        public bool IsCrouchHeld { get; set; }
        public double JumpTime { get; set; } = double.NegativeInfinity;
    }
}
