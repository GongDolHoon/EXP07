using System.IO;
using System.Text;
using UnityEngine;

namespace SeungHoon.Core
{
    class RegisterManager : MonoBehaviour, IManager
    {
        [SerializeField]
        private string m_participantCode;

        private readonly string m_vectionAbsolutePath = "Assets/Data/Vection/";
        private readonly string m_FMSAbsolutePath = "Assets/Data/FMS/";

        private string m_vectionPath = string.Empty;
        private string m_FMSPath = string.Empty;

        private FileStream m_vectionFileStream;
        private FileStream m_FMSFileStream;

        private StreamWriter m_vectionStreamWriter;
        public StreamWriter VectionWriter
        {
            get { return m_vectionStreamWriter; }
            private set { m_vectionStreamWriter = value;}
        }

        private StreamWriter m_FMSStreamWriter;
        public StreamWriter FMSWriter
        {
            get {  return m_FMSStreamWriter; }
            private set { m_FMSStreamWriter = value;}
        }

        public void InitManager()
        {
            StringBuilder vsb = new StringBuilder();
            vsb.Append(m_vectionAbsolutePath);
            vsb.Append(m_participantCode + ".csv");
            m_vectionPath = vsb.ToString();

            m_vectionFileStream = new FileStream(m_vectionPath, FileMode.Append, FileAccess.Write);
            m_vectionStreamWriter = new StreamWriter(m_vectionFileStream, System.Text.Encoding.Unicode);

            VectionWriter.WriteLine(string.Format("{0}", "Duration"));

            StringBuilder fsb = new StringBuilder();
            fsb.Append(m_FMSAbsolutePath);
            fsb.Append(m_participantCode + ".csv");
            m_FMSPath = fsb.ToString();

            m_FMSFileStream = new FileStream(m_FMSPath, FileMode.Append, FileAccess.Write);
            m_FMSStreamWriter = new StreamWriter(m_FMSFileStream, System.Text.Encoding.Unicode);

            FMSWriter.WriteLine(string.Format("{0}", "Score"));
        }

        public void UpdateManager()
        {
            
        }

        public void DestroyManager()
        {
            VectionWriter.Close();
            FMSWriter.Close();

            m_vectionFileStream.Close();
            m_FMSFileStream.Close();
        }
    }
}