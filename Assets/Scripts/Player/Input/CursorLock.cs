using UnityEngine;

namespace Player
{
    // 게임을 시작하면 마우스 커서를 화면 가운데에 잠그고 숨깁니다. 화면마다 하나만 둡니다.
    public sealed class CursorLock : MonoBehaviour
    {
        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
