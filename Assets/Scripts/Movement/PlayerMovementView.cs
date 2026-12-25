using UnityEngine;
using UnityEngine.AI;

namespace Movement
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class PlayerMovementView : MonoBehaviour
    {
        public Vector3 Position => gameObject.transform.position;
        private NavMeshAgent m_agent;
        
        private void Awake()
        {
            m_agent = gameObject.GetComponent<NavMeshAgent>();
            m_agent.updateRotation = false;
        }
        
        public void LookAt(Vector3 direction)
        {
            if (direction == Vector3.zero)
            {
                return;
            }

            transform.rotation = Quaternion.LookRotation(direction);
        }

        public void Move(Vector3 movement)
        {
            m_agent.Move(movement);
        }

        public void Wrap(Vector3 movement)
        {
            m_agent.Warp(movement);
        }
    }
}
