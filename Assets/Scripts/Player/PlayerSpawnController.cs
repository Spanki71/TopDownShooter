using Movement;
using States.Interfaces;
using UnityEngine;
using UnityEngine.AI;

namespace Player
{
    public class PlayerSpawnController : IController
    {
        private Transform m_spawnPoint;
        private PlayerMovementView m_playerMovement;
        private readonly PlayerMovementModel m_playerMovementModel;

        private PlayerMovementView m_currentPlayerMovement;
        public PlayerSpawnController(Transform spawnPoint,
            PlayerMovementView playerMovement,
            PlayerMovementModel playerMovementModel)
        {
            m_spawnPoint = spawnPoint;
            m_playerMovement = playerMovement;
            m_playerMovementModel = playerMovementModel;
        }

        public void Enter()
        {
            if (NavMesh.SamplePosition(m_spawnPoint.position, out NavMeshHit hit, 1000.0f, NavMesh.AllAreas))
            {
                m_currentPlayerMovement = Object.Instantiate(m_playerMovement, m_spawnPoint.position, m_spawnPoint.rotation);
                m_playerMovementModel.SetPlayer(m_currentPlayerMovement);
            }
            else
            {
                Debug.LogError("No NavMesh found");
            }
        }

        public void Exit()
        {
            Object.Destroy(m_playerMovement.gameObject);
            m_currentPlayerMovement =  null;
        }
    }
}