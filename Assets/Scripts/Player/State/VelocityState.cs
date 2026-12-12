using UnityEngine;

namespace Player
{
    // 플레이어의 현재 걷기·떨어짐 속도를 다음 프레임까지 보관하는 상태 클래스
    public class VelocityState
    {
        // 보관 중인 걷기 속도(위아래를 뺀 방향)를 돌려준다
        public Vector3 WalkVelocity { get; private set; }

        // 보관 중인 걷기 속도의 크기(초당 미터, 다음 FixedUpdate에 다시 구하지 않으려고 같이 보관)를 돌려준다
        public float WalkSpeed { get; private set; }

        // 보관 중인 떨어짐 속도(위아래 방향, 점프 포함)를 돌려준다
        public float VerticalSpeed { get; private set; }

        // 이번 FixedUpdate의 걷기 속도·걷기 속도 크기를 보관한다
        public void StoreWalk(Vector3 walkVelocity, float walkSpeed)
        {
            WalkVelocity = walkVelocity;
            WalkSpeed = walkSpeed;
        }

        public void StoreVertical(float verticalSpeed)
        {
            VerticalSpeed = verticalSpeed;
        }
    }
}
