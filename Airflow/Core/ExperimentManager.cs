using UnityEngine;
using SeungHoon.Core;
using SeungHoon.Event;
using System.Collections;

namespace SeungHoon.Core
{
    class ExperimentManager : MonoBehaviour, IManager
    {
        [SerializeField]
        private int m_targetReps;
        public int TargetReps { get { return m_targetReps; } set { m_targetReps = value; } }

        private Vector3 m_startPosition = Vector3.zero;

        [SerializeField]
        private GameObject m_UIPivot;

        private Vector3 m_UIZonePosition;
        private Vector3 m_playZonePosition;

        [SerializeField]
        private GameObject m_player;

        private bool m_isPaused = true;
        public bool IsPaused { get { return m_isPaused;} }

        public void InitManager()
        {
            m_playZonePosition = m_player.GetComponent<Transform>().position;
            m_startPosition = Car.Instance.transform.position;
            m_UIZonePosition = m_UIPivot.transform.position;

            RaceEventBus.Subscribe(Util.ERaceEvent.Ready, moveToUIZone);
            RaceEventBus.Subscribe(Util.ERaceEvent.Pause, moveToUIZoneInSeconds);
            RaceEventBus.Subscribe(Util.ERaceEvent.Resume, moveToPlayZoneInSeconds);
        }

        public void UpdateManager()
        {

        }

        public void InitializeCarPosition()
        {
            Car.Instance.transform.position = m_startPosition;
            Car.Instance.transform.rotation = Quaternion.Euler(0.0F, 270.0F, 0.0F);
        }

        private void moveToUIZone()
        {
            m_player.transform.position = m_UIZonePosition;
        }

        private void moveToUIZoneInSeconds()
        {
            StartCoroutine(moveToUIZoneWhenFadeOut());
        }

        private void moveToPlayZone()
        {
            m_player.transform.position = m_playZonePosition;
            
        }

        private void moveToPlayZoneInSeconds()
        {
            StartCoroutine(moveToPlayZoneWhenFadeOut());
        }

        private IEnumerator moveToUIZoneWhenFadeOut()
        {
            yield return new WaitForSeconds(3.5F);

            moveToUIZone();
            m_isPaused = true;
        }

        private IEnumerator moveToPlayZoneWhenFadeOut()
        {
            yield return new WaitForSeconds(3.0F);

            moveToPlayZone();
            m_isPaused = false;
        }
    }
}