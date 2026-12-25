using System.Collections.Generic;
using Projectile;
using Source.Interfaces;
using States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Weapones
{
    public class PlayerWeaponController : IController, ITickable
    {
        private readonly InputAction m_fireAction;
        private readonly ProjectileView m_projectileView;
        private readonly Transform m_muzzleTransform;
        private readonly PlayerWeaponModel m_playerWeaponModel;
        private readonly PlayerWeaponView m_playerWeaponView;
        
        private List<ProjectileView> m_projectiles;
        
        public PlayerWeaponController(
            InputAction fireAction,
            PlayerWeaponModel playerWeaponModel,
            ProjectileView projectileView,
            Transform muzzleTransform)
        {
            m_fireAction = fireAction;
            m_playerWeaponModel = playerWeaponModel;
            m_projectileView = projectileView;
            m_muzzleTransform = muzzleTransform;
        }

        public void Enter()
        {
            m_projectiles = new List<ProjectileView>(256);
        }

        public void Exit()
        {
            ClearProjectiles();
        }

        public void Tick()
        {
            if (m_fireAction.IsPressed())
            {
                Debug.Log("Shoot");
                if (TryShoot())
                {
                    CreateAndInitProjectile();
                }
            }
            
            m_playerWeaponModel.Update();

            MoveProjectile();
        }

        private void MoveProjectile()
        {
            for (int i = 0; i < m_projectiles.Count; i++)
            {
                var projectile = m_projectiles[i];
                var delta = projectile.ProjectileSpeed * Time.deltaTime;

                if (projectile.IsFinished)
                {
                    Object.Destroy(projectile.gameObject);
                    m_projectiles.RemoveAt(i);
                }
                
                projectile.Move(delta);
            }
        }

        private void CreateAndInitProjectile()
        {
            var projectile = Object.Instantiate(
                m_projectileView,
                m_muzzleTransform.position,
                Quaternion.LookRotation(m_muzzleTransform.forward));
            
            m_playerWeaponModel.InitProjectile(projectile);
            m_projectiles.Add(projectile);
        }

        private bool TryShoot()
        {
            if (!m_playerWeaponModel.CanShoot)
            {
                return false;
            }
            
            m_playerWeaponModel.Shoot();
            return true;
        }

        private void ClearProjectiles()
        {
            for (int i = 0; i < m_projectiles.Count; i++)
            {
                Object.Destroy(m_projectiles[i].gameObject);
                m_projectiles.RemoveAt(i);
            }
            
            m_projectiles.Clear();
        }
    }
}