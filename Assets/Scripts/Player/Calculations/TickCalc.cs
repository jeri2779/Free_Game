using UnityEngine;

namespace Player
{
    // 입력·걷기 속도·땅 여부·점프 시작으로 이동 처리를 켜 둘지 계산하는 계산 클래스
    public class TickCalc
    {
        // 입력이 있거나, 아직 미끄러지거나, 땅 이동이 아니거나(공중·막 뛴 FixedUpdate), 천장 때문에 일어서기를 기다리면 이동 처리를 켜 둔다고 판단한다
        public bool ShouldRunMove(Vector2 moveInput, Vector3 walkVelocity, bool isGroundMove, bool wantsStand)
        {
            return moveInput != Vector2.zero || walkVelocity != Vector3.zero || !isGroundMove || wantsStand;
        }

    }
}
