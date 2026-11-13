using UnityEngine;

namespace Player
{
    // 질주 키·앞 이동·앉기 여부로 질주 여부와 땅 위 목표 걷기 속도를 계산하는 계산 클래스
    public class SpeedCalc
    {
        private readonly GroundSettings groundSettings;
        private readonly CrouchSettings crouchSettings;
        private readonly float sprintSpeed;
        private readonly float reachRate;

        // 설정을 받아 질주 속도와 초당 올라가는 속도를 한 번만 계산해 둔다
        public SpeedCalc(GroundSettings groundSettings, CrouchSettings crouchSettings, SprintSettings sprintSettings)
        {
            this.groundSettings = groundSettings;
            this.crouchSettings = crouchSettings;
            sprintSpeed = groundSettings.MoveSpeed * sprintSettings.SpeedScale;
            reachRate = (sprintSpeed - groundSettings.MoveSpeed) / sprintSettings.ReachTime;
        }

        // 질주 키를 누르고, 앞(W)이 들어간 이동이고, 앉아 있지 않으면 질주로 판단한다
        public bool CheckSprint(bool isSprintHeld, Vector2 moveInput, bool isCrouched)
        {
            return isSprintHeld && moveInput.y > 0f && !isCrouched;
        }

        // 질주면 지금 속도에서 도달 시간에 맞춰 올린 속도(최대 질주 속도), 앉았으면 앉기 속도, 아니면 걷기 속도를 목표로 계산한다
        public float GetTargetSpeed(bool isSprinting, bool isCrouched, float currentSpeed, float deltaTime)
        {
            float raisedSpeed = Mathf.Min(Mathf.Max(currentSpeed, groundSettings.MoveSpeed) + reachRate * deltaTime, sprintSpeed);
            float normalSpeed = isCrouched ? crouchSettings.CrouchSpeed : groundSettings.MoveSpeed;
            return isSprinting ? raisedSpeed : normalSpeed;
        }
    }
}
