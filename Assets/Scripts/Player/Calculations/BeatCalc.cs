using System;
using UnityEngine;

namespace Player
{
    // 입력·걷기 속도·땅 여부·점프 시작으로 박자 신호를 계속 받을지 계산하는 계산 클래스
    public class BeatCalc
    {
        // 입력이 있거나, 아직 미끄러지거나, 땅 이동이 아니거나(공중·막 뛴 박자), 천장 때문에 일어서기를 기다리면 박자를 계속 받는다고 판단한다
        public bool CheckKeepBeat(Vector2 moveInput, Vector3 walkVelocity, bool isGroundMove, bool isWantStand)
        {
            return moveInput != Vector2.zero || walkVelocity != Vector3.zero || !isGroundMove || isWantStand;
        }

        // 계속 받아야 하면 유지 함수, 아니면 해제 함수를 고른다
        public Action GetBeatAction(bool keepBeat, Action keepAction, Action stopAction)
        {
            return keepBeat ? keepAction : stopAction;
        }
    }
}
