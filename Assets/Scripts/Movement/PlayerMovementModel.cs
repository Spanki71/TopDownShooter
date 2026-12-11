using SO;
using UnityEngine;

namespace Movement
{
    public class PlayerMovementModel
    {
        private readonly PlayerConfig m_playerConfig;
        public PlayerMovementView PlayerMovementView => m_playerMovementView;
        public PlayerMovementView m_playerMovementView;

        public PlayerMovementModel(PlayerConfig playerConfig)
        {
            m_playerConfig = playerConfig;
        }

        public Vector3 GetOffset(Vector3 direction)
        {
            return direction * (m_playerConfig.m_speed * Time.deltaTime);
        }

        public void SetPlayer(PlayerMovementView playerMovementView)
        {
            m_playerMovementView = playerMovementView;
        }
        
        public PlayerMovementView GetPlayer()
        {
            return m_playerMovementView;
        }
    }
}