using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    // 누르고 있는 키와 한 번만 사용할 점프 입력을 구분합니다.
    [Serializable]
    public sealed class InputReader
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputActionReference sprintAction;
        [SerializeField] private InputActionReference crouchAction;
        [SerializeField] private InputActionReference viewAction;

        private Action inputChanged;
        private Action viewToggled;
        private bool inputEnabled = true;

        public InputState CurrentInput { get; private set; }
        public bool IsListening => inputEnabled && inputChanged != null;

        internal void ConnectInput(Action onInput, Action onView)
        {
            inputChanged = onInput;
            viewToggled = onView;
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
            RefreshInput();
        }

        // 다른 기능도 쓰는 액션은 끄지 않고 이 플레이어의 연결만 해제합니다.
        internal void DisconnectInput()
        {
            moveAction.action.performed -= SendMove;
            moveAction.action.canceled -= SendMove;
            jumpAction.action.performed -= SendJump;
            sprintAction.action.performed -= SendSprint;
            sprintAction.action.canceled -= SendSprint;
            crouchAction.action.performed -= SendCrouch;
            crouchAction.action.canceled -= SendCrouch;
            viewAction.action.performed -= SendView;
            inputChanged = null;
            viewToggled = null;
            CurrentInput = default;
        }

        internal void SetInputEnabled(bool isEnabled)
        {
            if (inputEnabled == isEnabled)
            {
                return;
            }

            inputEnabled = isEnabled;
            RefreshInput();
            inputChanged?.Invoke();
        }

        // 다시 켤 때 누르고 있는 키만 읽습니다. 점프와 시점 전환은 새 입력이 필요합니다.
        private void RefreshInput()
        {
            CurrentInput = default;
            if (IsListening)
            {
                CurrentInput = new InputState(moveAction.action.ReadValue<Vector2>(),
                    sprintAction.action.IsPressed(), crouchAction.action.IsPressed(), null);
            }
        }

        internal void ConsumeJump(bool startedJump)
        {
            if (startedJump)
            {
                CurrentInput = CurrentInput.WithJump(null);
            }
        }

        internal void StoreMove(Vector2 moveValue) => ApplyInput(CurrentInput.WithMove(moveValue));
        internal void StoreSprint(bool isHeld) => ApplyInput(CurrentInput.WithSprint(isHeld));
        internal void StoreCrouch(bool isHeld) => ApplyInput(CurrentInput.WithCrouch(isHeld));
        internal void PressJump() => ApplyInput(CurrentInput.WithJump(Time.fixedTimeAsDouble));

        private void ApplyInput(InputState nextInput)
        {
            if (IsListening)
            {
                CurrentInput = nextInput;
                inputChanged();
            }
        }

        private void SendMove(InputAction.CallbackContext callbackContext)
        {
            StoreMove(callbackContext.ReadValue<Vector2>());
        }

        private void SendJump(InputAction.CallbackContext callbackContext)
        {
            PressJump();
        }

        private void SendSprint(InputAction.CallbackContext callbackContext)
        {
            StoreSprint(callbackContext.ReadValueAsButton());
        }

        private void SendCrouch(InputAction.CallbackContext callbackContext)
        {
            StoreCrouch(callbackContext.ReadValueAsButton());
        }

        private void SendView(InputAction.CallbackContext callbackContext)
        {
            viewToggled?.Invoke();
        }
    }
}
