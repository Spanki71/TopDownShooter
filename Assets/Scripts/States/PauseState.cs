using Input;
using Pause;
using States.Interfaces;
using UnityEngine.InputSystem;

namespace States
{
    public class PauseState : IGameState, IActivate
    {
        private PauseView m_pauseView;
        private InputActionMap m_actionMap;
        private StateMachine m_stateMachine;

        private readonly InputAction m_goBackAction;
        
        
        public PauseState(PauseView pauseView, InputActionMap actionMap, StateMachine stateMachine)
        {
            m_goBackAction = actionMap.FindAction(InputActionNames.Back);
            m_pauseView = pauseView;
            m_actionMap = actionMap;
            m_stateMachine = stateMachine;
        }

        public void Enter()
        {
            m_pauseView.ChangeState(true);
        }

        public void Exit()
        {
            m_pauseView.ChangeState(false);
        }

        public void Activate()
        {
            m_actionMap.Enable();
            m_goBackAction.performed += OnGoBack;
        }
        
        public void Deactivate()
        {
            m_actionMap.Disable();
            m_goBackAction.performed -= OnGoBack;
        }
        
        private void OnGoBack(InputAction.CallbackContext obj)
        {
            m_stateMachine.PopState();
        }
    }
}