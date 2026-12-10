using UnityEngine;

namespace Player
{
    // 캐릭터가 단단한 물체로 볼 층(일어설 자리 검사와 땅 붙이기가 함께 쓰는 값)을 보관하는 설정 데이터
    [CreateAssetMenu(fileName = "SolidSettings", menuName = "Player/Solid Settings")]
    public class SolidSettings : ScriptableObject
    {
        [SerializeField] private LayerMask solidLayers = Physics.AllLayers;

        // 일어설 자리를 막거나 발밑 땅이 되는 물체의 층(플레이어 자신의 층은 빼야 한다)을 돌려준다
        public LayerMask SolidLayers => solidLayers;
    }
}
