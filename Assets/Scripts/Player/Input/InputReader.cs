using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    // 키보드를 읽어 연결된 캐릭터에게 입력을 건넵니다. 캐릭터는 누가 조종하는지 모릅니다.
    // 캐릭터가 준비된 뒤에 연결하려고 캐릭터보다 늦게 켜집니다.
    [DefaultExecutionOrder(1)]
    public sealed class InputReader : MonoBehaviour
    {
        [SerializeField] private MoveSequencer playerMover;
        [SerializeField] private ViewController viewControl;
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputActionReference sprintAction;
        [SerializeField] private InputActionReference crouchAction;
        [SerializeField] private InputActionReference viewAction;

        private InputState currentInput;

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
            RefreshInput();
        }

        // 다른 기능도 쓰는 액션은 끄지 않고 이 플레이어의 연결만 해제합니다.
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
            ApplyInput(default);
        }

        // 다시 켤 때 누르고 있는 키만 읽습니다. 점프와 시점 전환은 새 입력이 필요합니다.
        private void RefreshInput()
        {
            Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
            bool sprintHeld = sprintAction.action.IsPressed();
            bool crouchHeld = crouchAction.action.IsPressed();
            var heldInput = new InputState(moveInput, sprintHeld, crouchHeld);
            ApplyInput(heldInput);
        }

        private void ApplyInput(InputState nextInput)
        {
            currentInput = nextInput;
            playerMover.StoreInput(nextInput);
        }

        private void SendMove(InputAction.CallbackContext callbackContext)
        {
            Vector2 moveInput = callbackContext.ReadValue<Vector2>();
            InputState nextInput = currentInput.WithMove(moveInput);
            ApplyInput(nextInput);
        }

        private void SendJump(InputAction.CallbackContext callbackContext)
        {
            InputState nextInput = currentInput.WithJump(Time.fixedTimeAsDouble);
            ApplyInput(nextInput);
        }

        private void SendSprint(InputAction.CallbackContext callbackContext)
        {
            bool isHeld = callbackContext.ReadValueAsButton();
            InputState nextInput = currentInput.WithSprint(isHeld);
            ApplyInput(nextInput);
        }

        private void SendCrouch(InputAction.CallbackContext callbackContext)
        {
            bool isHeld = callbackContext.ReadValueAsButton();
            InputState nextInput = currentInput.WithCrouch(isHeld);
            ApplyInput(nextInput);
        }

        private void SendView(InputAction.CallbackContext callbackContext)
        {
            viewControl.ChangeView();
        }
    }
}
