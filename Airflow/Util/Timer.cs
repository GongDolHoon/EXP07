using SeungHoon.Core;
using SeungHoon.Event;
using System.Collections;
using UnityEngine;

namespace SeungHoon.Util
{
    /// <summary>
    /// 60초를 간격으로 실험을 관리해주는 클래스
    /// </summary>
    class Timer: MonoBehaviour
    {
        private float m_currentTime;
        private int m_reps;
        public int Reps { get { return m_reps; } private set { m_reps = value; } }

        [SerializeField]
        private float m_duration = 60.0F;
        public float Duration {  get { return m_duration; } set { m_duration = value; } }

        private void OnEnable()
        {
            RaceEventBus.Subscribe(ERaceEvent.Resume, startTimer);
        }

        private void OnDisable()
        {
            RaceEventBus.Unsubscribe(ERaceEvent.Resume, startTimer);
        }

        private void startTimer()
        {
            StartCoroutine(countDown());
        }

        private IEnumerator countDown()
        {
            m_currentTime = Duration;

            while(m_currentTime > 0.0F)
            {
                yield return new WaitForSeconds(1.0F);
                m_currentTime--;
            }

            m_reps++;
            Managers.Instance.Client.PublishPauseEvent();
        }
    }
}