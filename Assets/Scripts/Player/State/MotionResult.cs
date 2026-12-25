using UnityEngine;

namespace Player
{
    // 이동 한 번의 결과입니다. 다음 이동, 카메라, 애니메이션이 이것만 읽습니다.
    public readonly struct MotionResult
    {
        // 지면 보정 전의 실제 수평 속도입니다.
        public Vector3 ActualWalk { get; }
        public float WalkSpeed { get; }

        public float VerticalSpeed { get; }

        // 대시로 달리면 1, 아니면 0입니다.
        public float SprintRate { get; }

        public bool TouchesGround { get; }

        // 마지막으로 땅에 있던 시각입니다.
        public double GroundTime { get; }

        // 이미 쓴 점프 입력 시각입니다.
        public double? UsedJump { get; }

        public MotionResult(Vector3 actualWalk, float verticalSpeed, float sprintRate,
            bool touchesGround, double groundTime, double? usedJump)
        {
            ActualWalk = actualWalk;
            WalkSpeed = actualWalk.magnitude;
            VerticalSpeed = verticalSpeed;
            SprintRate = sprintRate;
            TouchesGround = touchesGround;
            GroundTime = groundTime;
            UsedJump = usedJump;
        }
    }
}
