using System;
using UnityEngine;

namespace Player
{
    // 서기·앉기 높이로 몸 높이·중심·보이는 크기·옮길 거리·몸 윗면 이동 거리와 일어설 자리 위치를 계산하는 계산 클래스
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

        // 서 있는 몸 크기와 앉기 설정을 받아 바뀌지 않는 값을 한 번만 계산해 둔다
        public SizeCalc(float standHeight, Vector3 standCenter, float bodyRadius, Vector3 standScale, CrouchSettings crouchSettings)
        {
            this.standHeight = standHeight;
            this.standCenter = standCenter;
            this.standScale = standScale;
            crouchHeight = crouchSettings.CrouchHeight;
            bottomOffset = standCenter + Vector3.down * (standHeight / HalfDivisor - bodyRadius);
            topOffset = standCenter + Vector3.up * (standHeight / HalfDivisor - bodyRadius);
            heightGap = Vector3.up * (standHeight - crouchHeight);
        }

        // 앉았으면 앉은 키, 아니면 서 있는 키를 몸 높이로 계산한다
        public float GetHeight(bool isCrouched)
        {
            return isCrouched ? crouchHeight : standHeight;
        }

        // 발 위치가 그대로 있도록 몸 높이에 맞춘 몸 중심을 계산한다
        public Vector3 GetCenter(float bodyHeight)
        {
            return standCenter + Vector3.up * ((bodyHeight - standHeight) / HalfDivisor);
        }

        // 서 있는 보이는 크기에서 키 방향만 몸 높이 비율로 줄인 보이는 크기를 계산한다
        public Vector3 GetBodyScale(float bodyHeight)
        {
            return new Vector3(standScale.x, standScale.y * bodyHeight / standHeight, standScale.z);
        }

        // 일어서면 일어설 때 옮길 거리 그대로, 앉으면 그 반대 방향으로 몸을 옮길 거리를 계산한다 (땅에서는 0)
        public Vector3 GetPoseShift(bool isCrouched, Vector3 standShift)
        {
            return isCrouched ? -standShift : standShift;
        }

        // 발 위치는 그대로 두고 키만 바꿨을 때 몸 윗면이 움직인 거리를 계산한다 (서 있으면 0)
        public Vector3 GetTopShift(float bodyHeight)
        {
            return Vector3.up * (bodyHeight - standHeight);
        }

        // 지금 일어선다면 몸이 옮겨질 거리를 계산한다 (땅에서는 0, 공중에서는 다리를 편 만큼 아래)
        public Vector3 GetStandShift(bool isGrounded)
        {
            return isGrounded ? Vector3.zero : -heightGap;
        }

        // 일어선 몸 모양의 아래쪽 구 중심 위치를 계산한다
        public Vector3 GetStandBottom(Vector3 bodyPosition, Vector3 standShift)
        {
            return bodyPosition + standShift + bottomOffset;
        }

        // 지금 몸 모양의 아래쪽 구 중심 위치를 계산한다 (발 기준이라 서도 앉아도 같은 높이)
        public Vector3 GetFootCenter(Vector3 bodyPosition)
        {
            return bodyPosition + bottomOffset;
        }

        // 일어선 몸 모양의 위쪽 구 중심 위치를 계산한다
        public Vector3 GetStandTop(Vector3 bodyPosition, Vector3 standShift)
        {
            return bodyPosition + standShift + topOffset;
        }

        // 자세가 바뀐 박자면 크기 적용 함수를, 아니면 유지 함수를 고른다
        public Action<float, Vector3, Vector3, Vector3> GetSizeAction(bool isPoseChanged, Action<float, Vector3, Vector3, Vector3> applyAction, Action<float, Vector3, Vector3, Vector3> keepAction)
        {
            return isPoseChanged ? applyAction : keepAction;
        }
    }
}
