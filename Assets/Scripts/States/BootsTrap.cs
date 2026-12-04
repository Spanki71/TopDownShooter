using UnityEngine;

namespace States
{
    public class BootsTrap : MonoBehaviour
    {
        [SerializeField] private Transform m_spawnPoint;
        private StateMachine m_stateMachine;
    }
}
