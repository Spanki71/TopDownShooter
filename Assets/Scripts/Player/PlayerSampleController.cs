using Movement;
using States.Interfaces;
using UnityEngine;
using UnityEngine.AI;

namespace Player
{
    public class PlayerSampleController : IController
    {
        private Transform m_spawnPoint;
        private readonly PlayerView m_playerView;

        private PlayerMovementView m_currentPlayerMovement;
        public PlayerSampleController(Transform spawnPoint,
            PlayerView playerView)
        {
            m_spawnPoint = spawnPoint;
            m_playerView = playerView;
        }

        public void Enter()
        {
            Vector3 position = m_spawnPoint.position;
            if (NavMesh.SamplePosition(m_spawnPoint.position, out NavMeshHit hit, 1000.0f, NavMesh.AllAreas))
            {
                position = hit.position;
            }
            else
            {
                Debug.LogError("No NavMesh found");
            }
            
            m_playerView.transform.SetPositionAndRotation(position, Quaternion.identity);
            m_playerView.gameObject.SetActive(true);
        }

        public void Exit()
        {
            m_playerView.gameObject.SetActive(false);
        }
    }
}