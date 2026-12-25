using Input;
using Pause;
using States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace States
{
    public class PauseState : IGameState, IActivate
    {

        private InputActionMap m_actionMap;
        private StateMachine m_stateMachine;
        private PauseView m_pauseView;

        private readonly InputAction m_goBackAction;
        
        
        public PauseState(InputActionMap actionMap, StateMachine stateMachine, PauseView pauseView)
        {
            m_goBackAction = actionMap.FindAction(InputActionNames.Back);
            m_actionMap = actionMap;
            m_stateMachine = stateMachine;
            m_pauseView = pauseView;
        }

        public void Enter()
        {
        }

        public void Exit()
        {
        }

        public void Activate()
        {
            m_actionMap.Enable();
            m_goBackAction.performed += OnGoBack;
            m_pauseView.ChangeState(true);
        }
        
        public void Deactivate()
        {
            m_actionMap.Disable();
            m_goBackAction.performed -= OnGoBack;
            m_pauseView.ChangeState(false);
        }
        
        private void OnGoBack(InputAction.CallbackContext obj)
        {
            m_stateMachine.PopState();
        }
    }
}