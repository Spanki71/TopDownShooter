using UnityEngine;
using UnityEngine.InputSystem.Controls;

namespace Projectile
{
    public class ProjectileView : MonoBehaviour
    {
        public float ProjectileSpeed => m_speed;
        public bool IsFinished => m_distanceLeft <= 0f;
        
        private float m_distanceLeft;
        private float m_speed;
        public void Init(float distance, float speed, float damage)
        {
            m_distanceLeft = distance;
            m_speed = speed;
        }

        public void Move(float delta)
        {
            transform.position += transform.forward * delta;
            m_distanceLeft -= delta;
        }
    }
}