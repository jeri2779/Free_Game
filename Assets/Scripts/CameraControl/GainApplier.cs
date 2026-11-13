using Unity.Cinemachine;

namespace CameraControl
{
    // 계산된 Gain 을 Cinemachine 마우스 입력의 좌우·위아래 축에 적용하는 적용 클래스
    public class GainApplier
    {
        private readonly CinemachineInputAxisController axisController;
        private readonly string yawAxisName;
        private readonly string pitchAxisName;

        // Gain 을 적용할 Cinemachine 마우스 입력 부품과, 그 카메라가 좌우·위아래 축에 붙인 이름을 받아 둔다
        public GainApplier(CinemachineInputAxisController axisController, string yawAxisName, string pitchAxisName)
        {
            this.axisController = axisController;
            this.yawAxisName = yawAxisName;
            this.pitchAxisName = pitchAxisName;
        }

        // 계산된 좌우 Gain 을 좌우 축 입력에 적용한다
        public void ApplyYawGain(float yawGain)
        {
            axisController.GetController(yawAxisName).Input.Gain = yawGain;
        }

        // 계산된 위아래 Gain 을 위아래 축 입력에 적용한다
        public void ApplyPitchGain(float pitchGain)
        {
            axisController.GetController(pitchAxisName).Input.Gain = pitchGain;
        }
    }
}
