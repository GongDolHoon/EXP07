using SeungHoon.Core;
using SeungHoon.Event;
using SeungHoon.Util;
using System.Collections;
using UnityEngine;
using UnityEngine.Diagnostics;

namespace SeungHoon.UI
{
    class HeadUpDisplayUI: BaseUI
    {
        enum EObjects
        {
            ManualUI,
            FirstTimeFMSUI,
            OtherTimeFMSUI,
            StartUI,
            FinishUI
        }

        #region Unity Event Methods
        private void OnEnable()
        {
            RaceEventBus.Subscribe(ERaceEvent.Ready, activateReadyStateHUDUI);
            RaceEventBus.Subscribe(ERaceEvent.Resume, disableAllHUD);
            RaceEventBus.Subscribe(ERaceEvent.Pause, activateFMSUI);
            RaceEventBus.Subscribe(ERaceEvent.Pause, activateButtonUI);
        }

        private void OnDisable()
        {
            RaceEventBus.Unsubscribe(ERaceEvent.Ready, activateReadyStateHUDUI);
            RaceEventBus.Unsubscribe(ERaceEvent.Resume, disableAllHUD);
            RaceEventBus.Unsubscribe(ERaceEvent.Pause, activateFMSUI);
            RaceEventBus.Unsubscribe(ERaceEvent.Pause, activateButtonUI);
        }

        private void Awake()
        {
            bindUI();
        }
        #endregion

        private void activateReadyStateHUDUI()
        {
            StartCoroutine(activateReadyStateHUDUIAfterFadeOut(4.0f));
        }

        private void activateFMSUI()
        {
            StartCoroutine(activateFMSUIAfterFadeOut(3.6F));
        }

        private void activateButtonUI()
        {
            StartCoroutine(activateStartUIAfterFadeOut(3.6F));
        }

        private void bindUI()
        {
            Bind<GameObject>(typeof(EObjects));
            disableAllHUD();
        }

        private void disableAllHUD()
        {
            StartCoroutine(disableAllHUDUI());
        }

        private void setActiveManualUI()
        {
            Get<GameObject>((int)EObjects.ManualUI).SetActive(true);
        }

        private void setActiveFirstTimeFMSUI()
        {
            Get<GameObject>((int)EObjects.FirstTimeFMSUI).SetActive(true);
        }

        private void setActiveOtherTimeFMSUI()
        {
            Get<GameObject>((int)EObjects.OtherTimeFMSUI).SetActive(true);
        }

        private void setActiveStartUI()
        {
            Get<GameObject>((int)EObjects.StartUI).SetActive(true);
        }

        private void setActiveFinishUI()
        {
            Get<GameObject>((int)EObjects.FinishUI).SetActive(true);
        }

        private IEnumerator disableAllHUDUI()
        {
            yield return null;

            Get<GameObject>((int)EObjects.ManualUI).SetActive(false);
            Get<GameObject>((int)EObjects.FirstTimeFMSUI).SetActive(false);
            Get<GameObject>((int)EObjects.OtherTimeFMSUI).SetActive(false);
            Get<GameObject>((int)EObjects.StartUI).SetActive(false);
            Get<GameObject>((int)EObjects.FinishUI).SetActive(false);

            yield return null;
        }

        private IEnumerator activateReadyStateHUDUIAfterFadeOut(float duration)
        {
            yield return new WaitForSeconds(duration);

            setActiveManualUI();
            setActiveStartUI();
        }

        private IEnumerator activateFMSUIAfterFadeOut(float duration)
        {
            yield return new WaitForSeconds(duration);

            Timer timer = FindObjectOfType<Timer>();

            if (timer.Reps == 1)
            {
                setActiveFirstTimeFMSUI();
            }
            else
            {
                setActiveOtherTimeFMSUI();
            }
        }

        private IEnumerator activateStartUIAfterFadeOut(float duration)
        {
            yield return new WaitForSeconds(duration);

            Timer timer = FindObjectOfType<Timer>();
            setActiveStartUI();
        }
    }
}