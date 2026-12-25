using System;
using Movement;
using UnityEngine;
using UnityEngine.AI;

namespace Weapones
{
    public class PlayerWeaponView : MonoBehaviour
    {
        public Transform Muzzle => m_muzzle;
        public PlayerMovementView PlayerMovementView => m_playerMovementView;
        
        [SerializeField] private Transform m_muzzle;
        [SerializeField] private PlayerMovementView m_playerMovementView;
    }
}