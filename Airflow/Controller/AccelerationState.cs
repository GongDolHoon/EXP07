using UnityEngine;
using SeungHoon.Core;
using SeungHoon.Util;

namespace SeungHoon.Controller
{
    /// <summary>
    /// Subclass of AState to control acceleration state.
    /// </summary>
    class AccelerationState : AState
    {
        public AccelerationState(CarController controller)
            :base(controller)
        {

        }

        public override void OnEnterState()
        {
            Debug.Log("Enter the State: [Acceleration]");
        }

        public override void OnExitState()
        {
            Debug.Log("Exit the State: [Acceleration]");
        }

        public override void OnUpdateState()
        {
            if (Car.Instance.GetSpeed() >= CarController.MaxSpeed)
            {
                Car.Instance.StateMachine.ChangeState(EState.Idle);
            }
            else
            {
                CarController.Accelerate(0.5f);
            }
        }
    }
}