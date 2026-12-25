using System;
using UnityEngine.LowLevel;

namespace Player
{
    // 이동 중, 보간 중, 멈춤, 꺼짐은 여기서만 바꿉니다. 멈추면 우리 코드는 한 번도 불리지 않습니다.
    public sealed class LoopController
    {
        // 단계 하나가 불렸을 때 할 일입니다.
        private sealed class LoopPhase
        {
            public Func<PlayerLoopSystem, PlayerLoopSystem> GetLoop;
            public Action RunTick;
            public Action RunFrame;
            public Action StartLoop;
            public Func<Action> PickPhase;
        }

        private readonly LoopPhase movingPhase;
        private readonly LoopPhase blendPhase;
        private readonly LoopPhase idlePhase;
        private readonly LoopPhase offPhase;
        private LoopPhase currentPhase;
        private bool needsMove;
        private bool isBlendDone;

        public LoopController(Action runMove, Action runFrame)
        {
            var loopCalc = new LoopCalc(RunTick, RunFrame);
            movingPhase = new LoopPhase
            {
                GetLoop = loopCalc.GetTickLoop,
                RunTick = runMove,
                RunFrame = runFrame,
                StartLoop = SkipLoop,
                PickPhase = PickMoving
            };
            blendPhase = new LoopPhase
            {
                GetLoop = loopCalc.GetFrameLoop,
                RunTick = SkipLoop,
                RunFrame = runFrame,
                StartLoop = EnterMoving,
                PickPhase = PickBlend
            };
            idlePhase = new LoopPhase
            {
                GetLoop = loopCalc.GetIdleLoop,
                RunTick = SkipLoop,
                RunFrame = SkipLoop,
                StartLoop = EnterMoving,
                PickPhase = PickIdle
            };
            offPhase = new LoopPhase
            {
                GetLoop = loopCalc.GetIdleLoop,
                RunTick = SkipLoop,
                RunFrame = SkipLoop,
                StartLoop = SkipLoop,
                PickPhase = PickIdle
            };
            currentPhase = offPhase;
        }

        public void StartLoops()
        {
            needsMove = true;
            currentPhase.StartLoop();
        }

        public void EnableLoops()
        {
            needsMove = true;
            EnterMoving();
        }

        // 꺼져 있는 동안에는 입력이 와도 움직이지 않습니다.
        public void DisableLoops()
        {
            ChangePhase(offPhase);
        }

        public void FinishTick(bool shouldRunMove)
        {
            needsMove = shouldRunMove;
            UpdatePhase();
        }

        public void FinishFrame(bool blendDone)
        {
            isBlendDone = blendDone;
            UpdatePhase();
        }

        private void RunTick()
        {
            currentPhase.RunTick();
        }

        private void RunFrame()
        {
            currentPhase.RunFrame();
        }

        private void UpdatePhase()
        {
            Action nextChange = currentPhase.PickPhase();
            nextChange();
        }

        private Action PickMoving()
        {
            if (needsMove)
            {
                return SkipLoop;
            }

            return EnterBlend;
        }

        private Action PickBlend()
        {
            if (isBlendDone)
            {
                return EnterIdle;
            }

            return SkipLoop;
        }

        // 멈춘 뒤에는 새 입력, 시점 전환으로만 다시 움직입니다.
        private Action PickIdle()
        {
            return SkipLoop;
        }

        private void EnterMoving()
        {
            ChangePhase(movingPhase);
        }

        private void EnterBlend()
        {
            ChangePhase(blendPhase);
        }

        private void EnterIdle()
        {
            ChangePhase(idlePhase);
        }

        private void ChangePhase(LoopPhase nextPhase)
        {
            currentPhase = nextPhase;
            PlayerLoopSystem currentLoop = PlayerLoop.GetCurrentPlayerLoop();
            PlayerLoopSystem nextLoop = nextPhase.GetLoop(currentLoop);
            PlayerLoop.SetPlayerLoop(nextLoop);
        }

        private static void SkipLoop()
        {
        }
    }
}
