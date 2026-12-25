using Movement;
using Source.Interfaces;
using States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aim
{
    public class PlayerAnimController : IController, ITickable
    {
        private readonly InputAction m_aimAction;
        private readonly Camera _camera;
        private readonly PlayerMovementView m_playerMovementView;
        private PlayerAimModel m_playerAimModel;
        public PlayerAnimController(
            Camera camera,
            InputAction aimAction,
            PlayerMovementView playerMovementView,
            PlayerAimModel playerAimModel)
        {
            m_aimAction = aimAction;
            _camera = camera;
            m_playerMovementView = playerMovementView;
            m_playerAimModel = playerAimModel;
        }

        public void Enter()
        {
            m_aimAction.performed += AimActionOnPerfomed;
        }

        public void Exit()
        {
            m_aimAction.performed -= AimActionOnPerfomed;
        }

        public void Tick()
        {
            m_playerMovementView.LookAt(m_playerAimModel.Direction);
        }
        
        public void AimActionOnPerfomed(InputAction.CallbackContext ctx)
        {
            Vector3 cursorPoint = GetCursorPoint(ctx.ReadValue<Vector2>());
            m_playerAimModel.SetOffset(cursorPoint - m_playerMovementView.Position);
        }

        private Vector3 GetCursorPoint(Vector2 position)
        {
            Ray ray = _camera.ScreenPointToRay(position);
            float distance = (m_playerMovementView.Position.y - ray.origin.y) / ray.direction.y;
            return ray.GetPoint(distance);
        }
    }
}