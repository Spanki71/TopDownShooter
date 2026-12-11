using UnityEngine;
using UnityEngine.AI;

namespace Movement
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class PlayerMovementView : MonoBehaviour
    {
        private NavMeshAgent m_agent;

        public void Move(Vector3 movement)
        {
            m_agent.Move(movement);
        }

        private void Awake()
        {
            m_agent = gameObject.GetComponent<NavMeshAgent>();
        }

        public void Wrap(Vector3 movement)
        {
            m_agent.Warp(movement);
        }
    }
}
