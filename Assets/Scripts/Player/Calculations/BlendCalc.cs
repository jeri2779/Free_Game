using UnityEngine;

namespace Player
{
    // 같은 보간 비율로 모델과 카메라의 위치·회전을 계산합니다.
    public class BlendCalc
    {
        // 마지막 FixedUpdate가 시작된 뒤 지난 시간을 FixedUpdate 간격으로 나눈 값(0~1)을 섞는 비율로 계산한다
        public float GetBlendRate(double frameTime, double tickTime, float tickLength)
        {
            double elapsedTime = frameTime - tickTime;
            float blendRate = (float)(elapsedTime / tickLength);
            return Mathf.Clamp01(blendRate);
        }

        // 바로 전 FixedUpdate 위치와 이번 FixedUpdate 위치를 섞는 비율만큼 섞은 위치를 계산한다
        public Vector3 BlendPosition(Vector3 previousPosition, Vector3 currentPosition, float blendRate)
        {
            return Vector3.Lerp(previousPosition, currentPosition, blendRate);
        }

        // 이전 회전과 현재 회전 사이에서 표시할 회전을 계산합니다.
        public Quaternion BlendRotation(Quaternion previousRotation, Quaternion currentRotation, float blendRate)
        {
            return Quaternion.Slerp(previousRotation, currentRotation, blendRate);
        }
    }
}
