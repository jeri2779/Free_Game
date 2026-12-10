using UnityEngine;

namespace Player
{
    // 캐릭터 돌리기에 쓰는 숫자 값(가려는 방향으로 돌아가는 시간)을 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "TurnSettings", menuName = "Player/Turn Settings")]
    public class TurnSettings : ScriptableObject
    {
        [SerializeField] private float turnTime = 0.12f;

        // 캐릭터가 가려는 방향으로 돌아가는 데 걸리는 시간(초, 작을수록 빨리 돈다)을 돌려준다
        public float TurnTime => turnTime;
    }
}
