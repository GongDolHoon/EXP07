using UnityEngine;

namespace SeungHoon.Core
{
    class FMSManager : IManager
    {
        private int m_score;
        public int Score
        {
            get { return m_score; }
            set
            {
                if (value >= 20)
                {
                    m_score = 20;
                }
                else if (value <= 0)
                {
                    m_score = 0;
                }
                else
                {
                    m_score = value;
                }
            }
        }

        private int m_prevScore;

        public int PreviousScore
        {
            get { return m_prevScore; }
            private set { m_prevScore = value; }
        }

        public void InitManager()
        {
            m_score = 0;
        }

        public void UpdateManager()
        {

        }

        public void RegisterData()
        {
            PreviousScore = Score;
            Score = 0;
            Managers.Instance.Register.FMSWriter.WriteLine(
                string.Format("{0}", PreviousScore));
        }
    }
}