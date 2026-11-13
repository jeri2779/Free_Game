using UnityEngine;

namespace Player
{
    // 질주에 쓰는 숫자 값(속도 배율·도달 시간·카메라 거리 배율·카메라 이동 시간)을 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "SprintSettings", menuName = "Player/Sprint Settings")]
    public class SprintSettings : ScriptableObject
    {
        [SerializeField] private float speedScale = 2f;
        [SerializeField] private float reachTime = 1f;
        [SerializeField] private float cameraScale = 1.5f;
        [SerializeField] private float cameraTime = 1f;

        // 걷기 속도에 곱해 질주 속도를 만드는 배율을 돌려준다
        public float SpeedScale => speedScale;

        // 걷기 속도에서 질주 속도까지 올라가는 데 걸리는 시간(초)을 돌려준다
        public float ReachTime => reachTime;

        // 질주 카메라가 평소 카메라 거리보다 멀어지는 배율을 돌려준다
        public float CameraScale => cameraScale;

        // 카메라가 멀어지거나 돌아오는 데 걸리는 시간(초)을 돌려준다 (카메라 좌우·위아래 되돌리기 시간과 같으면 마우스를 움직이는 동안 멈춘다)
        public float CameraTime => cameraTime;
    }
}
