using UnityEngine;

namespace SeungHoon.Controller
{ 
    /// <summary>
    /// Abstract class (or base class) about car's state.
    /// </summary>
    abstract class AState
    {
        private CarController m_carController;
        protected CarController CarController { get { return m_carController; } private set { m_carController = value; } }

        public AState(CarController controller)
        {
            m_carController = controller;
        }

        public abstract void OnEnterState();
        public abstract void OnExitState();
        public abstract void OnUpdateState();
    }
}