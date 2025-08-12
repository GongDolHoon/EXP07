using SeungHoon.Event;
using SeungHoon.Util;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering.Universal;
using UnityEngine;

namespace SeungHoon.Core
{
    /// <summary>
    /// Manage some managers effectively.
    /// </summary>
    class Managers : Singleton<Managers>
    {
        private ClientManager m_clientManager = new ClientManager();
        public ClientManager Client {  get { return m_clientManager; } private set { m_clientManager = value; } }

        private ExperimentManager m_experimentManager;
        public ExperimentManager Experiment {  get { return m_experimentManager; } private set {  m_experimentManager = value; } }

        private FMSManager m_FMSManager = new FMSManager();
        public FMSManager FMS {  get { return m_FMSManager; } private set { m_FMSManager = value; } }

        private InputManager m_InputManager;
        public InputManager Input { get { return m_InputManager; } private set { m_InputManager = value; } }

        private VectionManager m_vectionManager;
        public VectionManager Vection {  get { return m_vectionManager; } private set { m_vectionManager = value; } }

        private RegisterManager m_registerManager;
        public RegisterManager Register { get { return m_registerManager; } private set { m_registerManager = value; } }

        private List<IManager> managers = new List<IManager>();

        #region Unity Event Methods
        private void OnEnable()
        {
            RaceEventBus.Subscribe(ERaceEvent.Pause, Vection.RegisterData);
            RaceEventBus.Subscribe(ERaceEvent.Finish, Vection.RegisterData);
            RaceEventBus.Subscribe(ERaceEvent.Resume, Vection.InitializeData);
            RaceEventBus.Subscribe(ERaceEvent.Resume, FMS.RegisterData);
        }

        private void OnDisable()
        {
            RaceEventBus.Unsubscribe(ERaceEvent.Pause, Vection.RegisterData);
            RaceEventBus.Unsubscribe(ERaceEvent.Finish, Vection.RegisterData);
            RaceEventBus.Unsubscribe(ERaceEvent.Resume, Vection.InitializeData);
            RaceEventBus.Unsubscribe(ERaceEvent.Resume, FMS.RegisterData);
        }

        public override void Awake()
        {
            m_vectionManager = GetComponent<VectionManager>();
            m_InputManager = GetComponent<InputManager>();
            m_experimentManager = GetComponent<ExperimentManager>();
            m_registerManager = GetComponent<RegisterManager>();

            managers.Add(m_experimentManager);
            managers.Add(m_InputManager);
            managers.Add(m_FMSManager);
            managers.Add(m_vectionManager);
            managers.Add(m_clientManager);
            managers.Add(m_registerManager);

            foreach (IManager manager in managers)
            {
                manager.InitManager();
            }
        }

        private void Update()
        {
            foreach (IManager manager in managers)
            {
                manager.UpdateManager();
            }
        }

        private void OnDestroy()
        {
            Register.DestroyManager();
        }
        #endregion
    }
}