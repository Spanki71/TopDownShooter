using SO;

namespace Dash
{
    public class DashModel
    {
        public float dashDistance => m_playerConfig.DashDistance;
        private readonly PlayerConfig m_playerConfig;
        
        public DashModel(PlayerConfig playerConfig)
        {
            m_playerConfig = playerConfig; 
        }
        
        
    }
}