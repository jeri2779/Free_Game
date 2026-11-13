using UnityEngine;

namespace CursorControl
{
    // 플레이 중 마우스 커서를 화면 가운데에 잠그고 숨기는 상태를 적용하는 컴포넌트
    public class CursorLockApplier : MonoBehaviour
    {
        // 시작할 때 커서에 잠금·숨김 상태를 적용한다
        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
