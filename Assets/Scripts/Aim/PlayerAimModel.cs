using UnityEngine;

namespace Aim
{
    public class PlayerAimModel
    {
        public Vector3 Direction => m_offset.normalized; 
        private Vector3 m_offset;
        public void SetOffset(Vector3 value)
        {
            if (value == Vector3.zero)
            {
                return;
            }

            m_offset = value;
            m_offset.y = 0f;
        }
    }
}