using Dash;
using Pause;
using Player;
using Projectile;
using SO;
using TopDownCamera;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Source
{
    public class Carpet : MonoBehaviour
    {
        public Camera Camera => m_camera;
        public Transform PlayerSpawnPoint => m_playerSpawnPoint;
        public PlayerView PlayerView => m_playerView;
        public PlayerConfig PlayerConfig => m_playerConfig;
        public FollowCamera FollowCamera => m_followCamera;
        public PauseView PauseView => m_pauseView;
        public DashView DashView => m_dashView;
        public WeaponConfig WeaponeConfig => m_weaponeConfig;
        public ProjectileView ProjectileView => m_projectileView;

        [SerializeField] private Camera m_camera;
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerView m_playerView;
        [SerializeField] private PlayerConfig m_playerConfig;
        [SerializeField] private FollowCamera m_followCamera;
        [SerializeField] private PauseView m_pauseView;
        [SerializeField] private DashView m_dashView;
        [SerializeField] private WeaponConfig m_weaponeConfig;
        [SerializeField] private ProjectileView m_projectileView;
    }
}