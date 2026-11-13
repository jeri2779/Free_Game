using UnityEngine;

namespace Player
{
    // 점프에 쓰는 숫자 값(점프 높이·점프 버퍼 시간)을 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "JumpSettings", menuName = "Player/Jump Settings")]
    public class JumpSettings : ScriptableObject
    {
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float jumpBufferTime = 0.1f;

        // 점프로 올라가는 높이(미터)를 돌려준다
        public float JumpHeight => jumpHeight;

        // 땅에 닿기 전에 누른 점프 키를 기억해 두는 시간(초)을 돌려준다
        public float JumpBufferTime => jumpBufferTime;
    }
}
