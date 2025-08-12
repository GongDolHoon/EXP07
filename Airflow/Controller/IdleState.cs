using SeungHoon.Core;
using SeungHoon.Util;
using UnityEngine;

namespace SeungHoon.Controller
{
    /// <summary>
    /// Subclass of AState to control idle state.
    /// </summary>
    class IdleState : AState
    {
        public IdleState(CarController controller)
            : base(controller)
        {

        }

        public override void OnEnterState()
        {
            Debug.Log("Enter the State: [Idle]");
        }

        public override void OnExitState()
        {
            Debug.Log("Exit the State: [Idle]");
        }

        public override void OnUpdateState()
        {
            if(Car.Instance.GetSpeed() < CarController.MinSpeed)
            {
                Car.Instance.StateMachine.ChangeState(EState.Acceleration);
            }
            else
            {
                CarController.Accelerate(0.1f);
            }
        }
    }
}