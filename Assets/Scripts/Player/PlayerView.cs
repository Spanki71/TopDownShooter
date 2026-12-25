using Movement;
using UnityEngine;

namespace Player
{
    public class PlayerView : MonoBehaviour
    {
        public PlayerMovementView PlayerMovementView => m_playerMovementView;
        public Transform Muzzle => m_muzzle;
        [SerializeField] private PlayerMovementView m_playerMovementView;
        [SerializeField] private Transform m_muzzle;
    }
}