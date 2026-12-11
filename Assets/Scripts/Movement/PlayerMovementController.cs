using States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Movement
{
    public class PlayerMovementController : IController
    {
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly InputAction m_moveAction;

        private PlayerMovementView m_playerMovementView;
        
        public PlayerMovementController(
            PlayerMovementModel playerMovementModel,
            InputActionMap inputActionMap)
        {
            m_playerMovementModel = playerMovementModel;

            m_moveAction = inputActionMap.FindAction("Move");
        }

        public void Enter()
        {
            m_playerMovementView = m_playerMovementModel.GetPlayer();
        }

        public void Exit()
        {
        }

        public void Update()
        {
            var move = m_moveAction.ReadValue<Vector2>();
            Debug.Log(m_moveAction);
            if (move == Vector2.zero)
            {
                return;
            }

            var movement = m_playerMovementModel.GetOffset(new  Vector3(move.x, 0, move.y));
            m_playerMovementView.Move(movement);
        }
    }
}