using UnityEngine;

namespace Player
{
    // 앉기에 쓰는 숫자 값(앉은 키·앉아 걷기 속도)을 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "CrouchSettings", menuName = "Player/Crouch Settings")]
    public class CrouchSettings : ScriptableObject
    {
        [SerializeField] private float crouchHeight = 1f;
        [SerializeField] private float crouchSpeed = 2.5f;

        // 앉았을 때 캐릭터 높이(미터)를 돌려준다
        public float CrouchHeight => crouchHeight;

        // 앉아서 걷는 속도(초당 미터)를 돌려준다
        public float CrouchSpeed => crouchSpeed;
    }
}
