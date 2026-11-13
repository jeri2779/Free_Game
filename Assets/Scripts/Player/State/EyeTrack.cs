using UnityEngine;

namespace Player
{
    // 마지막 두 박자의 카메라 기준점 위치를 화면 사이 보간용으로 보관하는 상태 클래스
    public class EyeTrack
    {
        // 바로 전 박자의 카메라 기준점 위치(월드 좌표)를 돌려준다
        public Vector3 PreviousEye { get; private set; }

        // 이번 박자의 카메라 기준점 위치(월드 좌표)를 돌려준다
        public Vector3 CurrentEye { get; private set; }

        // 이번 박자 위치를 보관하고, 직전 위치는 바로 전 박자 위치로 넘긴다
        public void StoreTickEye(Vector3 eyePosition)
        {
            PreviousEye = CurrentEye;
            CurrentEye = eyePosition;
        }

        // 시작하거나 멈출 때 두 위치를 같은 값으로 보관한다 (다시 출발할 때 옛 위치로 튀지 않게 함)
        public void StoreStartEye(Vector3 eyePosition)
        {
            PreviousEye = eyePosition;
            CurrentEye = eyePosition;
        }
    }
}
