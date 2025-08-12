using SeungHoon.Core;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Valve.VR;
using SeungHoon.Util;
using SeungHoon.Event;

namespace SeungHoon.UI
{
    class StartUI: BaseUI
    {
        enum EImages
        {
            LoadingBar
        }

        enum ETexts
        {
            Percentage
        }

        private SteamVR_Action_Boolean m_rightTriggerButtonPressed;
        private SteamVR_Action_Boolean m_leftTriggerButtonPressed;

        private Timer m_timer;

        [SerializeField]
        private float m_triggerButtonDuration = 3.0f;

        private float m_fillValue = 0.0f;

        #region Unity Event Methods
        private void Awake()
        {
            Bind<Image>(typeof(EImages));
            Bind<TMP_Text>(typeof(ETexts));

            m_rightTriggerButtonPressed = SteamVR_Actions.experiment_RInteractUI;
            m_leftTriggerButtonPressed = SteamVR_Actions.experiment_LInteractUI;

            m_timer = FindObjectOfType<Timer>();
        }

        private void Start()
        {
            Managers.Instance.Input.TriggerAction -= pressBothTriggerButton;
            Managers.Instance.Input.TriggerAction += pressBothTriggerButton;
        }

        private void LateUpdate()
        {
            Get<Image>((int)EImages.LoadingBar).fillAmount = m_fillValue;

            int percentage = (int)(m_fillValue * 100);
            Get<TMP_Text>((int)ETexts.Percentage).text = percentage.ToString();

            if(percentage == 100)
            {
                if(m_timer.Reps == Managers.Instance.Experiment.TargetReps)
                {
                    Managers.Instance.Client.PublishFinishEvent();
                }
                else
                {
                    Managers.Instance.Client.PublishResumeEvent();
                }
            }
        }
        #endregion

        private void pressBothTriggerButton()
        {
            if (isBothControllerPressed() == true)
            {
                m_fillValue = Mathf.Min(1.0f, m_fillValue + Time.deltaTime / m_triggerButtonDuration);
            }
            else
            {
                m_fillValue = Mathf.Max(0.0f, m_fillValue - (Time.deltaTime / m_triggerButtonDuration) / 2);
            }
        }

        private bool isBothControllerPressed()
        {
            return m_rightTriggerButtonPressed.GetState(SteamVR_Input_Sources.Any)
                && m_leftTriggerButtonPressed.GetState(SteamVR_Input_Sources.Any);
        }
    }
}