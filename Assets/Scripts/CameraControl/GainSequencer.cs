using Unity.Cinemachine;
using UnityEngine;

namespace CameraControl
{
    // 시작할 때 감도 읽기 → Gain 계산 → Gain 적용 순서대로 담당들을 부르는 진행 컴포넌트
    [RequireComponent(typeof(CinemachineInputAxisController))]
    public class GainSequencer : MonoBehaviour
    {
        [SerializeField] private LookSettings lookSettings;
        // 이 카메라의 Cinemachine 좌우 축 입력 이름 (궤도 카메라 "Look Orbit X", Pan Tilt 카메라 "Look X (Pan)")
        [SerializeField] private string yawAxisName = "Look Orbit X";
        // 이 카메라의 Cinemachine 위아래 축 입력 이름 (궤도 카메라 "Look Orbit Y", Pan Tilt 카메라 "Look Y (Tilt)")
        [SerializeField] private string pitchAxisName = "Look Orbit Y";

        // 시작할 때 감도 읽기 → 계산 → 적용 순서로 담당들을 부른다
        private void Start()
        {
            var gainCalc = new GainCalc();
            var gainApplier = new GainApplier(GetComponent<CinemachineInputAxisController>(), yawAxisName, pitchAxisName);
            float lookSensitivity = lookSettings.LookSensitivity;
            gainApplier.ApplyYawGain(gainCalc.GetYawGain(lookSensitivity));
            gainApplier.ApplyPitchGain(gainCalc.GetPitchGain(lookSensitivity));
        }
    }
}
