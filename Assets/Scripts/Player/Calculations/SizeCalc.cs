using UnityEngine;

namespace Player
{
    // 서기·앉기 높이로 캐릭터 높이·중심·모델 크기·판정 윗면 이동 거리와 일어설 자리 위치를 계산하는 계산 클래스
    public class SizeCalc
    {
        // 높이의 절반을 구할 때 나누는 수
        private const float HalfDivisor = 2f;

        private readonly Vector3 standCenter;
        private readonly Vector3 standScale;
        private readonly Vector3 bottomOffset;
        private readonly Vector3 topOffset;

        public float StandHeight { get; }
        public float CrouchHeight { get; }

        public SizeCalc(CharacterController playerBody, Vector3 modelScale, CrouchSettings crouchSettings)
        {
            StandHeight = playerBody.height;
            standCenter = playerBody.center;
            standScale = modelScale;
            float bodyRadius = playerBody.radius;
            CrouchHeight = crouchSettings.CrouchHeight;
            float sphereOffset = StandHeight / HalfDivisor - bodyRadius;
            bottomOffset = standCenter + Vector3.down * sphereOffset;
            topOffset = standCenter + Vector3.up * sphereOffset;
        }

        // 발 위치가 그대로 있도록 캐릭터 높이에 맞춘 캐릭터 중심을 계산한다
        public Vector3 GetCenter(float bodyHeight)
        {
            return standCenter + Vector3.up * ((bodyHeight - StandHeight) / HalfDivisor);
        }

        // 서 있는 모델 크기에서 키 방향만 캐릭터 높이 비율로 줄인 모델 크기를 계산한다
        public Vector3 GetBodyScale(float bodyHeight)
        {
            return new Vector3(standScale.x, standScale.y * bodyHeight / StandHeight, standScale.z);
        }

        // 키가 바뀔 때 몸을 옮길 거리를 계산한다 (liftRate가 0이면 발이 땅에 붙어 있어 옮기지 않는다)
        public Vector3 GetPoseShift(float currentHeight, float nextHeight, float liftRate)
        {
            return Vector3.up * ((currentHeight - nextHeight) * liftRate);
        }

        // 발 위치는 그대로 두고 키만 바꿨을 때 캐릭터 판정 윗면이 움직인 거리를 계산한다 (서 있으면 0)
        public Vector3 GetTopShift(float bodyHeight)
        {
            return Vector3.up * (bodyHeight - StandHeight);
        }

        // 캐릭터 판정의 아래쪽 구 중심 위치를 계산한다 (발 기준이라 서도 앉아도 같은 높이)
        public Vector3 GetFootCenter(Vector3 bodyPosition)
        {
            return bodyPosition + bottomOffset;
        }

        // 일어선 캐릭터 판정의 위쪽 구 중심 위치를 계산한다
        public Vector3 GetStandTop(Vector3 bodyPosition)
        {
            return bodyPosition + topOffset;
        }
    }
}
