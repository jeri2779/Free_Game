using Unity.Cinemachine;
using UnityEngine;

namespace CameraControl
{
    [System.Serializable]
    public sealed class GainSetup
    {
        [SerializeField] private LookSettings lookSettings;
        // 이 카메라의 Cinemachine 좌우 축 입력 이름 (궤도 카메라 "Look Orbit X", Pan Tilt 카메라 "Look X (Pan)")
        [SerializeField] private string yawAxisName = "Look Orbit X";
        // 이 카메라의 Cinemachine 위아래 축 입력 이름 (궤도 카메라 "Look Orbit Y", Pan Tilt 카메라 "Look Y (Tilt)")
        [SerializeField] private string pitchAxisName = "Look Orbit Y";

        // Source 감도를 마우스 한 칸당 회전 각도로 바꿉니다.
        private const float DegreePerCount = 0.022f;

        public void ApplyGain(CinemachineCamera viewCamera)
        {
            var axisController = viewCamera.GetComponent<CinemachineInputAxisController>();
            float yawGain = lookSettings.LookSensitivity * DegreePerCount;
            axisController.GetController(yawAxisName).Input.Gain = yawGain;
            axisController.GetController(pitchAxisName).Input.Gain = -yawGain;
        }
    }
}
