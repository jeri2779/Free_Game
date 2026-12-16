using UnityEngine;

namespace Player
{
    // 서기·앉기 높이로 캐릭터 높이·중심·모델 크기·옮길 거리·판정 윗면 이동 거리와 일어설 자리 위치를 계산하는 계산 클래스
    public class SizeCalc
    {
        // 높이의 절반을 구할 때 나누는 수
        private const float HalfDivisor = 2f;

        private readonly float standHeight;
        private readonly float crouchHeight;
        private readonly Vector3 standCenter;
        private readonly Vector3 standScale;
        private readonly Vector3 bottomOffset;
        private readonly Vector3 topOffset;
        private readonly Vector3 heightGap;

        public Vector3 StandScale => standScale;

        public SizeCalc(CharacterController playerBody, Vector3 modelScale, CrouchSettings crouchSettings)
        {
            standHeight = playerBody.height;
            standCenter = playerBody.center;
            standScale = modelScale;
            float bodyRadius = playerBody.radius;
            crouchHeight = crouchSettings.CrouchHeight;
            bottomOffset = standCenter + Vector3.down * (standHeight / HalfDivisor - bodyRadius);
            topOffset = standCenter + Vector3.up * (standHeight / HalfDivisor - bodyRadius);
            heightGap = Vector3.up * (standHeight - crouchHeight);
        }

        // 앉았으면 앉은 키, 아니면 서 있는 키를 캐릭터 높이로 계산한다
        public float GetHeight(bool isCrouched)
        {
            if (isCrouched)
            {
                return crouchHeight;
            }

            return standHeight;
        }

        // 발 위치가 그대로 있도록 캐릭터 높이에 맞춘 캐릭터 중심을 계산한다
        public Vector3 GetCenter(float bodyHeight)
        {
            return standCenter + Vector3.up * ((bodyHeight - standHeight) / HalfDivisor);
        }

        // 서 있는 모델 크기에서 키 방향만 캐릭터 높이 비율로 줄인 모델 크기를 계산한다
        public Vector3 GetBodyScale(float bodyHeight)
        {
            return new Vector3(standScale.x, standScale.y * bodyHeight / standHeight, standScale.z);
        }

        // 일어서면 일어설 때 옮길 거리 그대로, 앉으면 그 반대 방향으로 캐릭터를 옮길 거리를 계산한다 (땅에서는 0)
        public Vector3 GetPoseShift(bool isCrouched, Vector3 standShift)
        {
            if (isCrouched)
            {
                return -standShift;
            }

            return standShift;
        }

        // 발 위치는 그대로 두고 키만 바꿨을 때 캐릭터 판정 윗면이 움직인 거리를 계산한다 (서 있으면 0)
        public Vector3 GetTopShift(float bodyHeight)
        {
            return Vector3.up * (bodyHeight - standHeight);
        }

        // 지금 일어선다면 캐릭터가 옮겨질 거리를 계산한다 (땅에서는 0, 공중에서는 다리를 편 만큼 아래)
        public Vector3 GetStandShift(bool isGrounded)
        {
            if (isGrounded)
            {
                return Vector3.zero;
            }

            return -heightGap;
        }

        // 일어선 캐릭터 판정의 아래쪽 구 중심 위치를 계산한다
        public Vector3 GetStandBottom(Vector3 bodyPosition, Vector3 standShift)
        {
            return bodyPosition + standShift + bottomOffset;
        }

        // 지금 캐릭터 판정의 아래쪽 구 중심 위치를 계산한다 (발 기준이라 서도 앉아도 같은 높이)
        public Vector3 GetFootCenter(Vector3 bodyPosition)
        {
            return bodyPosition + bottomOffset;
        }

        // 일어선 캐릭터 판정의 위쪽 구 중심 위치를 계산한다
        public Vector3 GetStandTop(Vector3 bodyPosition, Vector3 standShift)
        {
            return bodyPosition + standShift + topOffset;
        }

    }
}
