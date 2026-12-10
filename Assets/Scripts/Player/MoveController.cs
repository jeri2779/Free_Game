using UnityEngine;

namespace Player
{
    // 입력 접수·이동 계산·화면 표시·정지를 한 창구에서 연결합니다.
    public class MoveController
    {
        private readonly MoveSequencer moveSequencer;
        private readonly InputReader inputReader;
        private readonly LoopController loopController;
        private readonly PoseBlender poseBlender;
        private bool isStopping;

        public MoveController(MoveSequencer moveSequencer, InputReader inputReader, LoopController loopController, PoseBlender poseBlender)
        {
            this.moveSequencer = moveSequencer;
            this.inputReader = inputReader;
            this.loopController = loopController;
            this.poseBlender = poseBlender;
        }

        public void EnableMove()
        {
            inputReader.MoveChanged += SetMove;
            inputReader.JumpPressed += PressJump;
            inputReader.SprintChanged += SetSprint;
            inputReader.CrouchChanged += SetCrouch;
            inputReader.ViewToggled += ChangeView;
            ResetDisplay();
            loopController.StartLoops();
        }

        public void DisableMove()
        {
            inputReader.MoveChanged -= SetMove;
            inputReader.JumpPressed -= PressJump;
            inputReader.SprintChanged -= SetSprint;
            inputReader.CrouchChanged -= SetCrouch;
            inputReader.ViewToggled -= ChangeView;
            loopController.StopLoops();
        }

        public void SetMove(Vector2 moveInput)
        {
            isStopping = false;
            loopController.StartLoops();
            moveSequencer.StoreMove(moveInput);
        }

        public void SetSprint(bool isHeld)
        {
            isStopping = false;
            loopController.StartLoops();
            moveSequencer.StoreSprint(isHeld);
        }

        public void SetCrouch(bool isHeld)
        {
            isStopping = false;
            loopController.StartLoops();
            moveSequencer.StoreCrouch(isHeld);
        }

        public void PressJump()
        {
            isStopping = false;
            loopController.StartLoops();
            moveSequencer.PressJump();
        }

        public void ChangeView()
        {
            isStopping = false;
            loopController.StartLoops();
            moveSequencer.ChangeView();
            ResetDisplay();
        }

        public void TickMove()
        {
            moveSequencer.RunMove();
            MovePose currentPose = moveSequencer.ReadPose();
            poseBlender.StorePose(currentPose);
            StopMoveTick();
        }

        public void UpdateVisuals()
        {
            bool isThirdView = !moveSequencer.IsFirstView;
            poseBlender.UpdatePose(isThirdView);
            StopFrameLoop();
        }

        private void ResetDisplay()
        {
            MovePose currentPose = moveSequencer.ReadPose();
            bool isThirdView = !moveSequencer.IsFirstView;
            poseBlender.ResetPose(currentPose, isThirdView);
        }

        private void StopMoveTick()
        {
            if (!moveSequencer.ShouldRunMove)
            {
                isStopping = true;
                loopController.UseFrameLoop();
            }
        }

        private void StopFrameLoop()
        {
            if (isStopping && poseBlender.IsBlendDone)
            {
                isStopping = false;
                loopController.StopLoops();
            }
        }
    }
}
