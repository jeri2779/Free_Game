using UnityEngine;

namespace Player
{
    // 걷기·떨어짐 속도로 이번 프레임에 움직일 거리를 계산하는 계산 클래스
    public class DeltaCalc
    {
        // 걷기·떨어짐 속도를 합쳐 이번 프레임에 움직일 거리를 계산한다
        public Vector3 GetMoveDelta(Vector3 walkVelocity, float fallVelocity, float deltaTime)
        {
            return (walkVelocity + Vector3.up * fallVelocity) * deltaTime;
        }
    }
}
