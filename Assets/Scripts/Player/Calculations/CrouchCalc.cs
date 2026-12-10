using UnityEngine;

namespace Player
{
    // 앉기 키·질주 키·일어설 자리로 앉을지 설지 계산하는 계산 클래스
    public class CrouchCalc
    {
        // 앉기 키를 누르고 질주 키는 누르지 않았을 때만 앉고 싶다고 판단한다 (질주 키가 우선)
        public bool WantsCrouch(bool isCrouchHeld, bool isSprintHeld)
        {
            return isCrouchHeld && !isSprintHeld;
        }

        // 앉아 있는데 앉고 싶지 않으면 일어서고 싶다고 판단한다
        public bool WantsStand(bool isCrouched, bool wantsCrouch)
        {
            return isCrouched && !wantsCrouch;
        }

        // 앉고 싶거나, 앉아 있었는데 일어설 자리가 없으면 앉은 상태로 판단한다
        public bool IsCrouched(bool wantsCrouch, bool wasCrouched, bool hasRoom)
        {
            return wantsCrouch || (wasCrouched && !hasRoom);
        }

        // 이번 FixedUpdate의 앉음 여부가 지난 FixedUpdate와 다르면 자세가 바뀌었다고 판단한다
        public bool HasPoseChanged(bool isCrouched, bool wasCrouched)
        {
            return isCrouched != wasCrouched;
        }
    }
}
