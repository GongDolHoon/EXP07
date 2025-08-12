using System.Collections.Generic;
using UnityEngine;
using Valve.VR;

namespace SeungHoon.Core
{
    class VectionManager : MonoBehaviour, IManager
    {
        private SteamVR_Action_Boolean m_rightGripButtonPressed;
        private SteamVR_Action_Boolean m_leftGripButtonPressed;

        private float m_vectionDuration = 0.0F;

        private bool m_isVectionOccur = false;
        public bool IsVectionOccur { get { return m_isVectionOccur; } set { m_isVectionOccur = value; } }

        List<float> vectionDurations = new List<float>();

        private void Awake()
        {
            m_rightGripButtonPressed = SteamVR_Actions.experiment_FeelVection;
            m_leftGripButtonPressed = SteamVR_Actions.experiment_FeelVection;
        }

        public void InitManager()
        {
            Managers.Instance.Input.GripAction -= setVectionInteraction;
            Managers.Instance.Input.GripAction += setVectionInteraction;
        }

        public void UpdateManager()
        {
            if (IsVectionOccur)
            {
                m_vectionDuration += Time.deltaTime;
                Debug.Log(m_vectionDuration);
            }
        }

        public void InitializeData()
        {
            initializeVectionDuration();
        }

        public void RegisterData()
        {
            addVectionDurationInList();
            initializeVectionDuration();
        }

        private void addVectionDurationInList()
        {
            vectionDurations.Add(m_vectionDuration);
            Managers.Instance.Register.VectionWriter.WriteLine(
                string.Format("{0}", m_vectionDuration));
        }

        private void setVectionInteraction()
        {
            if (m_rightGripButtonPressed.GetStateDown(SteamVR_Input_Sources.Any))
            {
                IsVectionOccur = true;
            }

            if (m_leftGripButtonPressed.GetStateDown(SteamVR_Input_Sources.Any))
            {
                IsVectionOccur = true;
            }

            if (m_rightGripButtonPressed.GetStateUp(SteamVR_Input_Sources.Any))
            {
                IsVectionOccur = false;
            }

            if (m_leftGripButtonPressed.GetStateUp(SteamVR_Input_Sources.Any))
            {
                IsVectionOccur = false;
            }
        }

        private void initializeVectionDuration()
        {
            if (m_vectionDuration != 0.0F)
            {
                m_vectionDuration = 0.0F;
            }
        }
    }
}
