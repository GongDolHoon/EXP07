using UnityEngine;

namespace SeungHoon.Controller
{
    /// <summary>
    /// Subclass of AState to control deceleration state.
    /// </summary>
    class DecelerationState: AState
    {
        public DecelerationState(CarController controller)
            : base(controller)
        {

        }

        public override void OnEnterState()
        {
            Debug.Log("Enter the State: [Deceleration]");
        }

        public override void OnExitState()
        {
            Debug.Log("Exit the State: [Deceleration]");
        }

        public override void OnUpdateState()
        {
            CarController.Stop();
        }
    }
}