using System.Collections.Generic;
using TMPro.SpriteAssetUtilities;
using UnityEngine;

namespace SeungHoon.Util
{
    class UtilMethod
    {
        public static T GetOrAddComponent<T>(GameObject go) where T : Component
        {
            T component = go.GetComponent<T>();

            if (component == null)
            {
                go.AddComponent<T>();
            }

            return component;
        }

        public static GameObject FindChild(GameObject parent, string name = null, bool isRecursive = false)
        {
            Transform tr = FindChild<Transform>(parent, name, isRecursive);

            if (tr == null)
            {
                return null;
            }
            else
            {
                return tr.gameObject;
            }
        }

        public static T FindChild<T>(GameObject parent, string name = null, bool isRecursive = false) where T : UnityEngine.Object
        {
            if (parent == null)
            {
                return null;
            }

            if (isRecursive == false)
            {
                for (int i = 0; i < parent.transform.childCount; ++i)
                {
                    Transform transform = parent.transform.GetChild(i);

                    if (string.IsNullOrEmpty(name) || transform.name == name)
                    {
                        return transform.GetComponent<T>();
                    }
                }
            }
            else
            {
                T[] childs = parent.GetComponentsInChildren<T>();
                foreach (T child in childs)
                {
                    if (string.IsNullOrEmpty(name) || child.name == name)
                    {
                        return child;
                    }
                }
            }

            return null;
        }
    }
}