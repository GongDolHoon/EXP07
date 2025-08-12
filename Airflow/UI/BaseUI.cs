using System;
using System.Collections.Generic;
using UnityEngine;
using SeungHoon.Util;


namespace SeungHoon.UI
{
    public class BaseUI : MonoBehaviour
    {
        private Dictionary<Type, UnityEngine.Object[]> m_UIContainer
            = new Dictionary<Type, UnityEngine.Object[]>();

        protected void Bind<T>(Type type) where T : UnityEngine.Object
        {
            string[] names = Enum.GetNames(type);
            UnityEngine.Object[] objs = new UnityEngine.Object[names.Length];
            m_UIContainer.Add(typeof(T), objs);

            for (int i = 0; i < names.Length; ++i)
            {
                if (typeof(T) == typeof(GameObject))
                {
                    objs[i] = UtilMethod.FindChild(gameObject, names[i], true);
                }
                else
                {
                    objs[i] = UtilMethod.FindChild<T>(gameObject, names[i], true);
                }
            }
        }

        protected T Get<T>(int idx) where T : UnityEngine.Object
        {
            UnityEngine.Object[] objects = null;

            if (m_UIContainer.TryGetValue(typeof(T), out objects) == false)
            {
                return null;
            }
            else
            {
                return objects[idx] as T;
            }
        }
    }

}