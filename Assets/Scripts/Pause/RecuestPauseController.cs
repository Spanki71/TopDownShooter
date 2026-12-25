using System;
using States.Interfaces;
using UnityEngine.InputSystem;

namespace Pause
{
    public class RecuestPauseController : IController
    {
        private InputAction m_pauseInput;
        private Action m_goPause;
        public RecuestPauseController(InputAction pauseInput, Action goPause)
        {
            m_pauseInput = pauseInput;
            m_goPause = goPause;
        }

        public void Enter()
        {
            m_pauseInput.Enable();
            m_pauseInput.performed += PauseInputInputOnPerfomed;
        }

        public void Exit()
        {
            m_pauseInput.Disable();
            m_pauseInput.performed -= PauseInputInputOnPerfomed;
        }

        public void PauseInputInputOnPerfomed(InputAction.CallbackContext ctx)
        {
            m_goPause?.Invoke();
        }
    }
}