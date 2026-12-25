using Aim;
using Dash;
using Input;
using Movement;
using Pause;
using Player;
using Projectile;
using SO;
using Source;
using States.Interfaces;
using TopDownCamera;
using UnityEngine;
using UnityEngine.InputSystem;
using Weapones;

namespace States
{
    public class GamePlayState : IGameState, IActivate, IUpdatable
    {
        private readonly InputActionMap m_actionMap;
        private readonly StateMachine m_stateMachine;
        private readonly ControllersGroup m_controllersGroup;
        
        private PlayerView m_playerView;

        public GamePlayState(
            Transform playerSpawnPoint,
            InputActionMap actionMap,
            PlayerConfig playerConfig,
            WeaponConfig weaponConfig,
            FollowCamera followCamera,
            DashView dashView,
            StateMachine stateMachine,
            PlayerView playerView,
            Camera camera,
            ProjectileView projectileView)
        {
            m_stateMachine = stateMachine;
            m_actionMap = actionMap;
            m_controllersGroup = new ControllersGroup();
            
            m_playerView = Object.Instantiate(playerView, playerSpawnPoint);
            followCamera.SetTarget(m_playerView.transform);
            
            DashModel dashModel = new DashModel(playerConfig);
            InputAction dashInput = actionMap.FindAction(InputActionNames.Dash);
            InputAction goPause = actionMap.FindAction(InputActionNames.Pause);
            InputAction aim = actionMap.FindAction(InputActionNames.Aim);
            InputAction fire = actionMap.FindAction(InputActionNames.Fire);
            
            PlayerMovementModel playerMovementModel = new PlayerMovementModel(playerConfig);
            PlayerAimModel playerAimModel = new PlayerAimModel();
            PlayerWeaponModel playerWeaponModel = new PlayerWeaponModel(weaponConfig);
            
            PlayerMovementView playerMovementView = m_playerView.PlayerMovementView;
            m_controllersGroup.Add(new DashController(dashModel, dashView, dashInput, playerMovementView));
            m_controllersGroup.Add(new PlayerSampleController(playerSpawnPoint, m_playerView));
            m_controllersGroup.Add(new PlayerMovementController(playerMovementModel, playerMovementView, m_actionMap));
            m_controllersGroup.Add(new RecuestPauseController(goPause, GoPause));
            m_controllersGroup.Add(new PlayerAnimController(camera, aim, playerMovementView, playerAimModel));
            m_controllersGroup.Add(new PlayerWeaponController(fire, playerWeaponModel, projectileView, m_playerView.Muzzle));
        }

        public void Enter()
        {
            m_controllersGroup.Enter();
        }

        public void Exit()
        {
            m_controllersGroup.Exit();
            
            Object.Destroy(m_playerView);
            m_playerView = null;
        }
        
        public void Activate()
        {
            m_actionMap.Enable();
            //Application.focusChanged += ApplicationFocusChanged;
        }

        public void Deactivate()
        {
            m_actionMap.Disable();
            //Application.focusChanged -= ApplicationFocusChanged;
        }
        
        public void Update()
        {
            m_controllersGroup.Tick();
        }
        
        private void ApplicationFocusChanged(bool pause)
        {
            if (!pause)
            {
                GoPause();
            }
        }

        private void GoPause()
        {
            m_stateMachine.PushState<PauseState>();
        }
    }
}
