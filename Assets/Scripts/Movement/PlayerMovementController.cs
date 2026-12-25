using Input;
using Source.Interfaces;
using States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Movement
{
    public class PlayerMovementController : IController, ITickable
    {
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly PlayerMovementView m_playerMovementView;
        private readonly InputAction m_moveAction;

        
        public PlayerMovementController(
            PlayerMovementModel playerMovementModel,
            PlayerMovementView playerMovementView,
            InputActionMap inputActionMap)
        {
            m_playerMovementModel = playerMovementModel;
            m_playerMovementView = playerMovementView;

            m_moveAction = inputActionMap.FindAction(InputActionNames.Move);
        }

        public void Enter()
        {
        }

        public void Exit()
        {
        }

        public void Tick()
        {
            PlayerMove();
        }

        private void PlayerMove()
        {
            var move = m_moveAction.ReadValue<Vector2>();
            if (move == Vector2.zero)
            {
                return;
            }

            var movement = m_playerMovementModel.GetOffset(new  Vector3(move.x, 0, move.y));
            m_playerMovementView.Move(movement);
        }
    }
}