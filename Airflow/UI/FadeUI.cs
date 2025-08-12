using SeungHoon.Event;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SeungHoon.UI
{
    class FadeUI: BaseUI
    {
        enum EImages
        {
            FadeSource
        }

        [SerializeField]
        private float m_transparentDeltaValue;

        #region Unity Event Methods
        private void OnEnable()
        {
            RaceEventBus.Subscribe(Util.ERaceEvent.Ready, fadeOutAfterInImage);
            RaceEventBus.Subscribe(Util.ERaceEvent.Pause, fadeOutAfterInImage);
            RaceEventBus.Subscribe(Util.ERaceEvent.Resume, fadeOutAfterInImage);
        }

        private void OnDisable()
        {
            RaceEventBus.Unsubscribe(Util.ERaceEvent.Ready, fadeOutAfterInImage);
            RaceEventBus.Unsubscribe(Util.ERaceEvent.Pause, fadeOutAfterInImage);
            RaceEventBus.Unsubscribe(Util.ERaceEvent.Resume, fadeOutAfterInImage);
        }
        private void Awake()
        {
            bindUI();
        }
        #endregion

        private void bindUI()
        {
            Bind<Image>(typeof(EImages));
        }

        private void fadeInImage()
        {
            StartCoroutine(fadeIn());
        }
        private void fadeOutAfterInImage()
        {
            StartCoroutine(fadeOutAfterIn());
        }

        /// <summary>
        /// 검은 화면에서 서서히 밝아지는 것
        /// </summary>
        private IEnumerator fadeIn()
        {
            Image sourceImg = Get<Image>((int)EImages.FadeSource);

            while(sourceImg.color.a >= 0.0F)
            {
                sourceImg.color = new Color(sourceImg.color.r, sourceImg.color.g,
                    sourceImg.color.b, sourceImg.color.a - m_transparentDeltaValue);

                yield return new WaitForFixedUpdate();
            }
        }

        /// <summary>
        /// 원본 이미지에서 서서히 어두워지는 것
        /// </summary>
        private IEnumerator fadeOut()
        {
            Image sourceImg = Get<Image>((int)EImages.FadeSource);

            while(sourceImg.color.a <= 1.0F)
            {
                sourceImg.color = new Color(sourceImg.color.r, sourceImg.color.g,
                    sourceImg.color.b, sourceImg.color.a + m_transparentDeltaValue);
                
                yield return new WaitForFixedUpdate();
            }
        }
        
        private IEnumerator fadeOutAfterIn()
        {
            yield return fadeOut();
            yield return new WaitForSeconds(2.0F);
            yield return fadeIn();   
        }
    }
}