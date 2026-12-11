using Camera;
using Movement;
using Player;
using SO;
using States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace States
{
    public class GamePlayState : IGameState, IActivate, IUpdatable
    {
        private readonly PlayerSpawnController m_playerSpawnController;
        private readonly PlayerMovementController m_playerMovementController;
        private readonly Transform m_spawnPoint;
        private InputActionMap m_actionMap;
        private FollowCamera m_followCamera;
        private PlayerMovementModel m_playerMovementModel;

        public GamePlayState(
            Transform playerSpawnPoint,
            PlayerMovementView playerMovementView,
            InputActionMap actionMap,
            PlayerConfig playerConfig,
            FollowCamera followCamera)
        {
            m_spawnPoint = playerSpawnPoint;
            m_followCamera = followCamera;
            m_actionMap = actionMap;
            m_playerMovementModel = new PlayerMovementModel(playerConfig);
            m_playerSpawnController = new PlayerSpawnController(playerSpawnPoint, playerMovementView, m_playerMovementModel);
            m_playerMovementController = new PlayerMovementController(m_playerMovementModel, m_actionMap);
        }

        public void Enter()
        {
            m_playerSpawnController.Enter();
            m_playerMovementController.Enter();
            
            m_followCamera.SetTarget(m_playerMovementModel.PlayerMovementView.transform);
        }

        public void Exit()
        {
            m_playerSpawnController.Exit();
            m_playerMovementController.Exit();
        }
        
        public void Activate()
        {
            m_actionMap.Enable();
        }

        public void Deactivate()
        {
            m_actionMap.Disable();
        }
        
        public void Update()
        {
            m_playerMovementController.Update();
        }
    }
}
