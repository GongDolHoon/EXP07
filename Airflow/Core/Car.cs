using UnityEngine;
using SeungHoon.Util;
using SeungHoon.Controller;
using NWH.VehiclePhysics2;
using NWH.VehiclePhysics2.Input;
using System.Collections;
using SeungHoon.Event;

namespace SeungHoon.Core
{
    class Car: Singleton<Car>
    {
        private StateMachine m_stateMachine;
        public StateMachine StateMachine { get { return m_stateMachine; } private set { m_stateMachine = value; } }

        private InputSystemVehicleInputProvider m_inputProvider;

        #region Unity Event Methods
        private void OnEnable()
        {
            RaceEventBus.Subscribe(ERaceEvent.Pause, changeStateToDeceleration);
            RaceEventBus.Subscribe(ERaceEvent.Pause, initializePosition);
            RaceEventBus.Subscribe(ERaceEvent.Resume, changeStateToAcceleration);
            RaceEventBus.Subscribe(ERaceEvent.Finish, changeStateToDeceleration);
        }

        private void OnDisable()
        {
            RaceEventBus.Unsubscribe(ERaceEvent.Pause, changeStateToDeceleration);
            RaceEventBus.Unsubscribe(ERaceEvent.Pause, initializePosition);
            RaceEventBus.Unsubscribe(ERaceEvent.Resume, changeStateToAcceleration);
            RaceEventBus.Unsubscribe(ERaceEvent.Finish, changeStateToDeceleration);
        }

        public override void Awake()
        {
            base.Awake();

            m_inputProvider = GetComponent<InputSystemVehicleInputProvider>();
        }

        private void Start()
        {
            init();
        }

        private void Update()
        {
            StateMachine?.UpdateState();
        }
        #endregion

        public float GetSpeed()
        {
            return GetComponent<Rigidbody>().velocity.magnitude;
        }

        public void SetThrottle(float throttle)
        {
            m_inputProvider._throttle = throttle;
        }

        public void SetBrakes(float brakes)
        {
            m_inputProvider._brakes = brakes;
        }

        private void init()
        {
            CarController carController = GetComponent<CarController>();
            StateMachine = new StateMachine(EState.Deceleration, new DecelerationState(carController));
            StateMachine.AddState(EState.Acceleration, new AccelerationState(carController));
            StateMachine.AddState(EState.Idle, new IdleState(carController));
        }

        private void changeStateToAcceleration()
        {
            StartCoroutine(changeStateToAccelerationInSeconds());
        }

        private void changeStateToDeceleration()
        {
            StateMachine?.ChangeState(EState.Deceleration);
        }

        private void initializePosition()
        {
            StartCoroutine(initializePositionInSeconds(3.4F));
        }

        private IEnumerator changeStateToAccelerationInSeconds()
        {
            // Fade in duration
            yield return new WaitForSeconds(10F);

            StateMachine?.ChangeState(EState.Acceleration);
        }

        private IEnumerator initializePositionInSeconds(float time)
        {
            yield return new WaitForSeconds(time);

            Managers.Instance.Experiment.InitializeCarPosition();
        }
    }
}