using Unity.Cinemachine;
using UnityEngine;

namespace CameraControl
{
    // 시작할 때 감도 읽기 → Gain 계산 → Gain 적용 순서대로 담당들을 부르는 진행 컴포넌트
    [RequireComponent(typeof(CinemachineInputAxisController))]
    public class GainSetup : MonoBehaviour
    {
        [SerializeField] private LookSettings lookSettings;
        // 이 카메라의 Cinemachine 좌우 축 입력 이름 (궤도 카메라 "Look Orbit X", Pan Tilt 카메라 "Look X (Pan)")
        [SerializeField] private string yawAxisName = "Look Orbit X";
        // 이 카메라의 Cinemachine 위아래 축 입력 이름 (궤도 카메라 "Look Orbit Y", Pan Tilt 카메라 "Look Y (Tilt)")
        [SerializeField] private string pitchAxisName = "Look Orbit Y";

        // Source 감도를 마우스 한 칸당 회전 각도로 바꿉니다.
        private const float DegreePerCount = 0.022f;

        private void Start()
        {
            var axisController = GetComponent<CinemachineInputAxisController>();
            float yawGain = lookSettings.LookSensitivity * DegreePerCount;
            axisController.GetController(yawAxisName).Input.Gain = yawGain;
            axisController.GetController(pitchAxisName).Input.Gain = -yawGain;
        }
    }
}
