using UnityEngine;

namespace CameraControl
{
    // 마우스로 카메라를 돌리는 감도 숫자(Source 엔진 sensitivity와 같은 뜻)를 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "LookSettings", menuName = "Camera/Look Settings")]
    public class LookSettings : ScriptableObject
    {
        [SerializeField] private float lookSensitivity = 3f;

        // Source 엔진 감도(기본 3, 마우스 1칸당 감도 × 0.022도 회전, 클수록 카메라가 빨리 돈다)를 돌려준다
        public float LookSensitivity => lookSensitivity;
    }
}
