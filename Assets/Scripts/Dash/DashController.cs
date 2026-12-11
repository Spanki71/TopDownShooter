using Movement;
using States.Interfaces;
using UnityEngine.InputSystem;

namespace Dash
{
    public class DashController : IController
    {
        private DashModel m_dashModel;
        private DashView m_dashView;
        private InputAction m_deshInput;
        private PlayerMovementView m_playerMovementView;

        public DashController(DashModel dashModel, DashView dashView, InputAction action, PlayerMovementView playerMovementView)
        {
            m_dashModel = dashModel;
            m_dashView = dashView;
            m_deshInput = action;
            m_playerMovementView = playerMovementView;
        }

        public void Enter()
        {
            m_deshInput.Enable();
            m_deshInput.performed += OnDeshPerformed;
        }

        public void Exit()
        {
            m_deshInput.Disable();
            m_deshInput.performed -= OnDeshPerformed;
        }
        
        private void OnDeshPerformed(InputAction.CallbackContext obj)
        {
            var test = DashTargetHelper.FindEnd(m_dashView.transform.position, m_dashView.transform.forward, m_dashModel.dashDistance);
            m_playerMovementView.Wrap(test);
        }

        public void SetTarget(PlayerMovementView playerMovementView)
        {
            m_playerMovementView = playerMovementView;
        }
    }
}