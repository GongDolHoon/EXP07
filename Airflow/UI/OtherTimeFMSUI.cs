using SeungHoon.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Valve.VR;

namespace SeungHoon.UI
{
    class OtherTimeFMSUI: BaseUI
    {
        enum ESliders
        {
            Prev_FMSSliderBar,
            Curr_FMSSliderBar
        }

        enum ETexts
        {
            Prev_Score,
            Curr_Score
        }

        private SteamVR_Action_Boolean m_increaseFMSScoreButtonPressed;
        private SteamVR_Action_Boolean m_decreaseFMSScoreButtonPressed;

        private float m_increaseFMSTimer = Mathf.Infinity;
        private float m_decreaseFMSTimer = Mathf.Infinity;

        private void OnEnable()
        {
            Get<Slider>((int)ESliders.Prev_FMSSliderBar).value = (float)Managers.Instance.FMS.PreviousScore;
            Get<TMP_Text>((int)ETexts.Prev_Score).text = Managers.Instance.FMS.PreviousScore.ToString();
        }

        private void Awake()
        {
            Bind<TMP_Text>(typeof(ETexts));
            Bind<Slider>(typeof(ESliders));

            m_increaseFMSScoreButtonPressed = SteamVR_Actions.experiment_IncreaseFMSScore;
            m_decreaseFMSScoreButtonPressed = SteamVR_Actions.experiment_DecreaseFMSScore;
        }

        private void Start()
        {
            Managers.Instance.Input.PadAction -= setFMSScore;
            Managers.Instance.Input.PadAction += setFMSScore;
        }

        private void Update()
        {
            m_increaseFMSTimer += Time.deltaTime;
            m_decreaseFMSTimer += Time.deltaTime;
        }

        private void LateUpdate()
        {
            Get<Slider>((int)ESliders.Curr_FMSSliderBar).value = (float)Managers.Instance.FMS.Score;
            Get<TMP_Text>((int)ETexts.Curr_Score).text = Managers.Instance.FMS.Score.ToString();
        }

        private void setFMSScore()
        {
            if (m_increaseFMSScoreButtonPressed.GetState(SteamVR_Input_Sources.Any) && m_increaseFMSTimer >= 0.3F)
            {
                Managers.Instance.FMS.Score = Mathf.Min(20, Managers.Instance.FMS.Score + 1);
                m_increaseFMSTimer = 0.0F;
            }

            if (m_decreaseFMSScoreButtonPressed.GetState(SteamVR_Input_Sources.Any) && m_decreaseFMSTimer >= 0.3F)
            {
                Managers.Instance.FMS.Score = Mathf.Max(0, Managers.Instance.FMS.Score - 1);
                m_decreaseFMSTimer = 0.0F;
            }
        }
    }
}