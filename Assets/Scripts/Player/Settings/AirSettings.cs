using UnityEngine;

namespace Player
{
    // 공중 이동에 쓰는 숫자 값(공중 가속·밀기 한계·속도 상한)을 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "AirSettings", menuName = "Player/Air Settings")]
    public class AirSettings : ScriptableObject
    {
        [SerializeField] private float airAcceleration = 10f;
        [SerializeField] private float airPushLimit = 0.76f;
        [SerializeField] private float airSpeedLimit = 15f;

        // 공중에서 원하는 방향으로 밀어 주는 세기를 돌려준다
        public float AirAcceleration => airAcceleration;

        // 공중에서 원하는 방향으로 더할 수 있는 속도 한계(초당 미터)를 돌려준다
        public float AirPushLimit => airPushLimit;

        // 공중 수평 속도의 최대치(초당 미터)를 돌려준다
        public float AirSpeedLimit => airSpeedLimit;
    }
}
