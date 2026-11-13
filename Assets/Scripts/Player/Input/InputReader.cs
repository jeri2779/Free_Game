using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Player
{
    // Input System 액션의 알림을 받아 이동·점프·질주·앉기·시점 전환 알림으로 바꿔 전하는 입력 컴포넌트
    public class InputReader : MonoBehaviour
    {
        [FormerlySerializedAs("moveActionReference")] [SerializeField] private InputActionReference moveAction;
        [FormerlySerializedAs("jumpActionReference")] [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputActionReference sprintAction;
        [SerializeField] private InputActionReference crouchAction;
        [SerializeField] private InputActionReference viewAction;

        // 이동 입력(W/A/S/D)이 바뀌거나 끝났을 때 지금 이동 값을 알린다
        public event Action<Vector2> MoveChanged = delegate { };

        // 점프 키(Space)를 눌렀을 때 알린다
        public event Action JumpPressed = delegate { };

        // 질주 키(양쪽 Shift)를 누르거나 모두 뗐을 때 지금 누름 여부를 알린다
        public event Action<bool> SprintChanged = delegate { };

        // 앉기 키(양쪽 Ctrl)를 누르거나 모두 뗐을 때 지금 누름 여부를 알린다
        public event Action<bool> CrouchChanged = delegate { };

        // 시점 전환 키(V)를 눌렀을 때 알린다
        public event Action ViewToggled = delegate { };

        // 액션 알림에 전달 함수를 연결하고 액션을 켠다
        private void OnEnable()
        {
            moveAction.action.performed += SendMove;
            moveAction.action.canceled += SendMove;
            jumpAction.action.performed += SendJump;
            sprintAction.action.performed += SendSprint;
            sprintAction.action.canceled += SendSprint;
            crouchAction.action.performed += SendCrouch;
            crouchAction.action.canceled += SendCrouch;
            viewAction.action.performed += SendView;
            moveAction.action.Enable();
            jumpAction.action.Enable();
            sprintAction.action.Enable();
            crouchAction.action.Enable();
            viewAction.action.Enable();
        }

        // 액션 알림에서 전달 함수를 떼어 낸다
        private void OnDisable()
        {
            moveAction.action.performed -= SendMove;
            moveAction.action.canceled -= SendMove;
            jumpAction.action.performed -= SendJump;
            sprintAction.action.performed -= SendSprint;
            sprintAction.action.canceled -= SendSprint;
            crouchAction.action.performed -= SendCrouch;
            crouchAction.action.canceled -= SendCrouch;
            viewAction.action.performed -= SendView;
        }

        // 이동 액션 값이 바뀌거나 끝나면 지금 이동 값을 알린다
        private void SendMove(InputAction.CallbackContext callbackContext)
        {
            MoveChanged(callbackContext.ReadValue<Vector2>());
        }

        // 점프 액션이 눌리면 점프 누름을 알린다
        private void SendJump(InputAction.CallbackContext callbackContext)
        {
            JumpPressed();
        }

        // 질주 액션이 눌리거나 끝나면 지금 누름 여부를 알린다
        private void SendSprint(InputAction.CallbackContext callbackContext)
        {
            SprintChanged(callbackContext.ReadValueAsButton());
        }

        // 앉기 액션이 눌리거나 끝나면 지금 누름 여부를 알린다
        private void SendCrouch(InputAction.CallbackContext callbackContext)
        {
            CrouchChanged(callbackContext.ReadValueAsButton());
        }

        // 시점 전환 액션이 눌리면 시점 전환을 알린다
        private void SendView(InputAction.CallbackContext callbackContext)
        {
            ViewToggled();
        }
    }
}
