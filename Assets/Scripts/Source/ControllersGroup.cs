using System.Collections.Generic;
using Source.Interfaces;
using States.Interfaces;

namespace Source
{
    public class ControllersGroup
    {
        private readonly List<IController> m_controllers = new List<IController>();
        private readonly List<ITickable> m_tickable = new List<ITickable>();
        
        public void Add(IController controller)
        {
            m_controllers.Add(controller);
            if (controller is ITickable tickable)
            {
                m_tickable.Add(tickable);
            }
        }

        public void Tick()
        {
            foreach (var tickable in m_tickable)
            {
                tickable.Tick();
            }
        }

        public void Enter()
        {
            foreach (var controller in m_controllers)
            {
                controller.Enter();
            }
        }

        public void Exit()
        {
            foreach (var controller in m_controllers)
            {
                controller.Exit();
            }
        }
    }
}