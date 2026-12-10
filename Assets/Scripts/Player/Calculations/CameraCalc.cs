using UnityEngine;

namespace Player
{
    // 캐릭터 판정 윗면 이동 거리로 카메라 눈 위치를, 질주 여부와 실제 걷기 속도로 카메라를 멀리 둘지 계산하는 계산 클래스
    public class CameraCalc
    {
        private readonly Vector3 eyePosition;

        // 카메라 눈 위치(카메라가 따라가는 기준점)의 처음 위치를 보관한다
        public CameraCalc(Vector3 eyePosition)
        {
            this.eyePosition = eyePosition;
        }

        // 처음 눈 위치에 캐릭터 판정 윗면이 움직인 거리만 더한 눈 위치를 계산한다 (Source 엔진 눈높이처럼 공중에서 앉아도 화면 높이 유지)
        public Vector3 GetEyePosition(Vector3 topShift)
        {
            return eyePosition + topShift;
        }

        // 질주 중이고 실제로 움직이고 있으면 카메라를 멀리 둔다고 판단한다
        public bool UseFarDistance(bool isSprinting, Vector3 actualWalk)
        {
            return isSprinting && actualWalk != Vector3.zero;
        }

    }
}
