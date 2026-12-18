using System;
using States.Interfaces;
using UnityEngine.InputSystem;

namespace Pause
{
    public class RecuestPauseController : IController
    {
        private InputAction m_goPause;
        private readonly PauseView m_pauseView;
        public RecuestPauseController(InputAction goPause)
        {
            m_goPause = goPause;
        }

        public void Enter()
        {
            m_goPause.Enable();
        }

        public void Exit()
        {
            m_goPause.Disable();
        }
    }
}