using UnityEngine;

namespace SO
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "SO/PlayerConfig")]
    public class PlayerConfig :  ScriptableObject
    {
        [Range(0f, 100f)]
        public float m_speed = 50f;

        [Range(0f, 20f)]
        public float DashDistance = 10f;
        
        [Range(0f, 20f)]
        public float m_dashTime = 10f;
        
        [Range(0.1f, 5f)]
        public float cooldown = 2f;
    }
}