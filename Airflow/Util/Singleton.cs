using UnityEngine;

namespace SeungHoon.Util
{
    class Singleton<T>: MonoBehaviour where T: Component
    {
        private static T m_instance;
        public static T Instance
        {
            get
            {
                if (m_instance == null)
                {
                    m_instance = FindObjectOfType<T>();

                    if (m_instance == null)
                    {
                        GameObject instance = new GameObject();
                        instance.name = typeof(T).Name;
                        m_instance = instance.AddComponent<T>();
                    }
                }

                return m_instance;
            }
        }

        public virtual void Awake()
        {
            if (m_instance == null)
            {
                m_instance = this as T;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                DestroyImmediate(gameObject);
            }
        }
    }
}