using Camera;
using Dash;
using Input;
using Movement;
using Pause;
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
        private readonly InputActionMap m_actionMap;
        private readonly FollowCamera m_followCamera;
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly DashController m_dashController;
        private StateMachine m_stateMachine;
        private RecuestPauseController m_recuestPauseController;
        

        public GamePlayState(
            Transform playerSpawnPoint,
            PlayerMovementView playerMovementView,
            InputActionMap actionMap,
            PlayerConfig playerConfig,
            FollowCamera followCamera,
            DashView dashView,
            StateMachine stateMachine)
        {
            m_spawnPoint = playerSpawnPoint;
            m_followCamera = followCamera;

            DashModel dashModel = new DashModel(playerConfig);
            InputAction dashInput = actionMap.FindAction(InputActionNames.Dash);
            InputAction goPause = actionMap.FindAction(InputActionNames.Pause);
            m_dashController = new DashController(dashModel, dashView, dashInput, playerMovementView);
            
            
            
            
            m_actionMap = actionMap;
            m_playerMovementModel = new PlayerMovementModel(playerConfig);
            m_playerSpawnController = new PlayerSpawnController(playerSpawnPoint, playerMovementView, m_playerMovementModel);
            m_playerMovementController = new PlayerMovementController(m_playerMovementModel, m_actionMap);
            RecuestPauseController m_recuestPauseController = new RecuestPauseController(goPause);
        }

        public void Enter()
        {
            m_playerSpawnController.Enter();
            m_playerMovementController.Enter();
            m_dashController.Enter();
            
            m_followCamera.SetTarget(m_playerMovementModel.PlayerMovementView.transform);
            m_dashController.SetTarget(m_playerMovementModel.PlayerMovementView);
        }

        public void Exit()
        {
            m_playerSpawnController.Exit();
            m_playerMovementController.Exit();
            m_dashController.Exit();
        }
        
        public void Activate()
        {
            m_actionMap.Enable();
            Application.focusChanged += OnPauseHandler;
        }

        private void OnPauseHandler(bool pause)
        {
            if (!pause)
            {
                m_stateMachine.PushState<PauseState>();
            }
        }

        public void Deactivate()
        {
            m_actionMap.Disable();
            Application.focusChanged -= OnPauseHandler;
        }
        
        public void Update()
        {
            m_playerMovementController.Update();
        }
    }
}
