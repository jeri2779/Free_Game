using UnityEngine;

namespace Player
{
    // 애니메이션 연결에 쓰는 값(달리기 그림 기준 속도·속도별 발 맞춤 재생 배율·공중 그림 대기 시간)을 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "AnimSettings", menuName = "Player/Anim Settings")]
    public class AnimSettings : ScriptableObject
    {
        [SerializeField] private float runClipSpeed = 5.02f;
        [SerializeField] private AnimationCurve footRateCurve = new AnimationCurve();
        [SerializeField] private float fallDelay = 0.15f;

        // 달리기 그림이 원래 빠르기로 맞는 이동 속도(초당 미터, Run_N 클립의 발 속도를 측정한 값, 이보다 빠르면 그림을 빨리 재생한다)를 돌려준다
        public float RunClipSpeed => runClipSpeed;

        // 캐릭터 속도(초당 미터)별로 섞인 그림의 발 속도를 캐릭터 속도에 맞추는 재생 배율 곡선(측정한 캐릭터 속도 ÷ 발 속도)을 돌려준다
        public AnimationCurve FootRateCurve => footRateCurve;

        // 땅에서 떨어진 뒤 공중 그림으로 바꾸기까지 기다리는 시간(초)을 돌려준다
        public float FallDelay => fallDelay;
    }
}
