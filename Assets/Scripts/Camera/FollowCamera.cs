using System;
using UnityEngine;

namespace Camera
{
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Vector3 m_offset = new Vector3(0f, 12f, -8f);
        private Transform m_target;

        public void SetTarget(Transform target)
        {
            m_target = target;
        }

        private void LateUpdate()
        {
            Follow();
        }

        private void Follow()
        {
            if (m_target == null)
            {
                return;
            }
            
            transform.position = m_target.position + m_offset;
        }
    }
}