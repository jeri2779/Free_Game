namespace CameraControl
{
    // Source 엔진 감도로 Cinemachine 좌우·위아래 Gain(마우스 1칸당 회전 각도)을 계산하는 계산 클래스
    public class GainCalc
    {
        // 마우스를 올리면 카메라가 내려오도록 위아래 Gain 에 붙이는 반대 부호
        private const float PitchInvertSign = -1f;

        // Source 엔진 마우스 1칸당 회전 각도(도, m_yaw·m_pitch 기본값)
        private const float DegreePerCount = 0.022f;

        // 감도에 1칸당 각도를 곱해 좌우(Yaw) Gain 을 계산한다
        public float GetYawGain(float lookSensitivity)
        {
            return lookSensitivity * DegreePerCount;
        }

        // 감도에 1칸당 각도와 반대 부호를 곱해 위아래(Pitch) Gain 을 계산한다
        public float GetPitchGain(float lookSensitivity)
        {
            return lookSensitivity * DegreePerCount * PitchInvertSign;
        }
    }
}
