using Projectile;
using SO;
using UnityEngine;

namespace Weapones
{
    public class PlayerWeaponModel
    {
        public bool CanShoot => m_cooldounLeft <= 0f;
        private readonly WeaponConfig m_weaponeConfig;
        private float m_cooldounLeft;

        public PlayerWeaponModel(WeaponConfig weaponeConfig)
        {
            m_weaponeConfig = weaponeConfig;
        }

        public void Shoot()
        {
            m_cooldounLeft = m_weaponeConfig.Cooldown;
        }

        public void Update()
        {
            if (m_cooldounLeft > 0f)
            {
                m_cooldounLeft -= Time.deltaTime;
            }
        }

        public void InitProjectile(ProjectileView projectileView)
        {
            projectileView.Init(m_weaponeConfig.AttackDistance, m_weaponeConfig.Speed, m_weaponeConfig.Damage);
        }
    }
    
}