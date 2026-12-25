using UnityEngine;

namespace Player
{
    // 이동 한 번의 결과입니다. 다음 이동, 카메라, 애니메이션이 이것만 읽습니다.
    public struct MotionResult
    {
        // 지면 보정 전의 수평 속도입니다.
        public Vector3 WalkVelocity;
        public float WalkSpeed;
        public float VerticalSpeed;

        // 대시로 달리면 1, 아니면 0입니다.
        public float SprintRate;
        public bool TouchesGround;

        // 마지막으로 땅에 있던 시각입니다.
        public double GroundTime;

        // 이미 쓴 점프 입력 시각입니다.
        public double? UsedJump;

        // 입력이 없어도 이동을 이어가야 하는지입니다.
        public bool KeepsMoving;

        public Vector3 GetDistance(float deltaTime)
        {
            return (WalkVelocity + Vector3.up * VerticalSpeed) * deltaTime;
        }
    }
}
