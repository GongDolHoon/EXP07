using Valve.VR;
using UnityEngine;
using SeungHoon.UI;
using System;
using Valve.VR.Extras;
using System.Collections.Generic;

namespace SeungHoon.Core
{
    class InputManager : MonoBehaviour, IManager
    {
        public Action PadAction = null;
        public Action TriggerAction = null;
        public Action GripAction = null;

        public void InitManager()
        {
         
        }

        public void UpdateManager()
        {
            // Input을 받지 않았을 때에 대한 처리

            if (GripAction != null)
            {
                GripAction.Invoke();
            }

            if (TriggerAction != null)
            {
                TriggerAction.Invoke();
            }

            if (PadAction != null)
            {
                PadAction.Invoke();
            }
        }
    }   
}
