using UnityEngine;

namespace Player
{
    // 떨어짐에 쓰는 숫자 값(중력 가속도·바닥 붙임 속도)을 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "GravitySettings", menuName = "Player/Gravity Settings")]
    public class GravitySettings : ScriptableObject
    {
        [SerializeField] private float gravityAcceleration = -9.81f;
        [SerializeField] private float groundStickSpeed = -2f;

        // 아래로 당기는 중력 가속도(초당 초당 미터)를 돌려준다
        public float GravityAcceleration => gravityAcceleration;

        // 땅에 서 있을 때 바닥에 붙여 두는 아래 방향 속도(초당 미터)를 돌려준다
        public float GroundStickSpeed => groundStickSpeed;
    }
}
