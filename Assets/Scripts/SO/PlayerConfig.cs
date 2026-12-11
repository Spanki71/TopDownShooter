using UnityEngine;

namespace SO
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "SO/PlayerConfig")]
    public class PlayerConfig :  ScriptableObject
    {
        [Range(0f, 100f)]
        public float m_speed = 50f;
    }
}