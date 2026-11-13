using System;
using UnityEngine;

namespace Player
{
    // 시점 전환 키로 다음 시점(1인칭·3인칭)과 그에 맞는 적용 함수, 3인칭 카메라가 이어받을 자리를 계산하는 계산 클래스
    public class ViewCalc
    {
        // 3인칭 카메라에게 알려줄 "기준점 뒤로 물러난 자리"의 거리(미터, Cinemachine은 방향만 보고 각도를 구하므로 0보다 크면 된다)
        private const float BackDistance = 5f;

        // 지금 시점의 반대(1인칭이면 3인칭, 3인칭이면 1인칭)를 다음 시점으로 계산한다
        public bool GetNextView(bool isFirstView)
        {
            return !isFirstView;
        }

        // 1인칭이면 1인칭 적용 함수를, 아니면 3인칭 적용 함수를 고른다
        public Action<Vector3, Quaternion> GetViewAction(bool isFirstView, Action<Vector3, Quaternion> firstAction, Action<Vector3, Quaternion> thirdAction)
        {
            return isFirstView ? firstAction : thirdAction;
        }

        // 기준점에서 지금 시선의 반대쪽으로 물러난 자리를 3인칭 카메라가 이어받을 위치로 계산한다 (위아래·좌우 각도를 함께 이어받게 함)
        public Vector3 GetOrbitStart(Vector3 targetPosition, Vector3 viewForward)
        {
            return targetPosition - viewForward * BackDistance;
        }

        // 지금 시선 방향을 3인칭 카메라가 이어받을 방향으로 계산한다
        public Quaternion GetOrbitLook(Vector3 viewForward)
        {
            return Quaternion.LookRotation(viewForward);
        }
    }
}
