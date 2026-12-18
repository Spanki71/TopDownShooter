using System;
using Camera;
using Dash;
using Input;
using Movement;
using Pause;
using SO;
using States;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Source
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private InputActionAsset m_inputActionAsset;
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerMovementView m_playerMovement;
        [SerializeField] private PlayerConfig m_playerConfig;
        [SerializeField] private FollowCamera m_followCamera;
        [SerializeField] private PauseView m_pauseView;
        [SerializeField] private DashView m_dashView;
    
        private StateMachine m_stateMachine;
        

        public void Awake()
        {
            m_stateMachine = new StateMachine();
            InputActionMap playerActionMap = m_inputActionAsset.FindActionMap(InputActionNames.PlayerActionMap);
            InputActionMap uiActionMap = m_inputActionAsset.FindActionMap(InputActionNames.uiActionMap);
            InputAction moveInputAction = m_inputActionAsset.FindAction(InputActionNames.Move);
            var inout = moveInputAction.ReadValue<Vector2>();
            Vector3 direction = new Vector3(inout.x, 0, inout.y);
            
            m_stateMachine.Register(new GamePlayState(m_playerSpawnPoint, m_playerMovement, playerActionMap, m_playerConfig, m_followCamera, m_dashView));
            m_stateMachine.Register(new PauseState(m_pauseView, uiActionMap, m_stateMachine));
        
            m_stateMachine.ChangeState<GamePlayState>();
        }

        private void Start()
        {
            Application.focusChanged += OnPause;
        }

        private void OnPause(bool isFocused)
        {
            if (!isFocused)
            {
                m_stateMachine.PushState<PauseState>();
            }
        }

        private void Update()
        {
            m_stateMachine.Update();
        }
    }
}
