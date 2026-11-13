using System;
using UnityEngine;

namespace Player
{
    // 화면 시각과 박자 시각으로 두 박자 사이 위치를 섞을 비율과 섞은 위치, 박자 끝 보관·마무리 함수를 계산하는 계산 클래스
    public class BlendCalc
    {
        // 마지막 박자가 시작된 뒤 지난 시간을 박자 간격으로 나눈 값(0~1)을 섞는 비율로 계산한다
        public float GetBlendRate(double frameTime, double tickTime, float tickLength)
        {
            return Mathf.Clamp01((float)((frameTime - tickTime) / tickLength));
        }

        // 바로 전 박자 위치와 이번 박자 위치를 섞는 비율만큼 섞은 위치를 계산한다
        public Vector3 GetBlendEye(Vector3 previousEye, Vector3 currentEye, float blendRate)
        {
            return Vector3.Lerp(previousEye, currentEye, blendRate);
        }

        // 박자를 계속 받으면 박자 위치 보관 함수를, 멈추면 두 위치를 같게 맞추는 보관 함수를 고른다
        public Action<Vector3> GetTrackAction(bool keepBeat, Action<Vector3> tickAction, Action<Vector3> stopAction)
        {
            return keepBeat ? tickAction : stopAction;
        }

        // 박자를 계속 받으면 유지 함수를, 멈추면 카메라 따라가기 대상을 실제 위치에 맞추는 마무리 함수를 고른다
        public Action<Vector3> GetFinishAction(bool keepBeat, Action<Vector3> holdAction, Action<Vector3> finishAction)
        {
            return keepBeat ? holdAction : finishAction;
        }
    }
}
