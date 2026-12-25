using System;
using Dash;
using Input;
using Movement;
using Pause;
using Player;
using SO;
using States;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Source
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private Carpet m_carpet;
        [SerializeField] private InputActionAsset m_inputActionAsset;
        private StateMachine m_stateMachine;
        

        public void Awake()
        {
            m_stateMachine = new StateMachine();
            InputActionMap playerActionMap = m_inputActionAsset.FindActionMap(InputActionNames.PlayerActionMap);
            InputActionMap uiActionMap = m_inputActionAsset.FindActionMap(InputActionNames.uiActionMap);
            InputAction moveInputAction = m_inputActionAsset.FindAction(InputActionNames.Move);
            var inout = moveInputAction.ReadValue<Vector2>();
            Vector3 direction = new Vector3(inout.x, 0, inout.y);
            
            m_stateMachine.Register(new GamePlayState(
                m_carpet.PlayerSpawnPoint,
                playerActionMap,
                m_carpet.PlayerConfig,
                m_carpet.WeaponeConfig,
                m_carpet.FollowCamera,
                m_carpet.DashView,
                m_stateMachine,
                m_carpet.PlayerView,
                m_carpet.Camera,
                m_carpet.ProjectileView));
            m_stateMachine.Register(new PauseState(uiActionMap, m_stateMachine, m_carpet.PauseView));
        
            m_stateMachine.ChangeState<GamePlayState>();
        }

        private void Update()
        {
            m_stateMachine.Update();
        }

        public void OnDestroy()
        {
            
        }
    }
}
