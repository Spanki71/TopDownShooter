using Interfaces;

namespace Movement
{
    public class PlayerMovementController : IController
    {
        private readonly PlayerMovemetnView m_playerMovemetnView;
        private readonly PlayerMovementModel m_playerMovementModel;

        public PlayerMovementController(PlayerMovemetnView playerMovemetnView, PlayerMovementModel playerMovementModel)
        {
            m_playerMovemetnView = playerMovemetnView;
            m_playerMovementModel =  playerMovementModel;
        }

        public void Enter()
        {
        }

        public void Exit()
        {
        }


    }
}