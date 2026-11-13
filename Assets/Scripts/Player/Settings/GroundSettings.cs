using UnityEngine;

namespace Player
{
    // 땅 위 이동에 쓰는 숫자 값(걷기 속도·가속·마찰·멈춤 기준)을 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "GroundSettings", menuName = "Player/Ground Settings")]
    public class GroundSettings : ScriptableObject
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float groundAcceleration = 10f;
        [SerializeField] private float groundFriction = 4f;
        [SerializeField] private float stopSpeed = 2.54f;

        // 걷기 속도(초당 미터)를 돌려준다
        public float MoveSpeed => moveSpeed;

        // 땅에서 원하는 방향으로 빨라지는 세기를 돌려준다
        public float GroundAcceleration => groundAcceleration;

        // 땅에서 속도를 줄이는 마찰 세기를 돌려준다
        public float GroundFriction => groundFriction;

        // 이 속도보다 느릴 때 이 속도 기준으로 마찰을 걸어 빨리 멈추게 하는 값(초당 미터)을 돌려준다
        public float StopSpeed => stopSpeed;
    }
}
