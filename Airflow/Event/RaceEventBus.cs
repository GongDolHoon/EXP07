using System.Collections.Generic;
using SeungHoon.Util;
using UnityEngine;
using UnityEngine.Events;

namespace SeungHoon.Event
{
    public class RaceEventBus
    {
        private static readonly Dictionary<ERaceEvent, UnityEvent>
            events = new Dictionary<ERaceEvent, UnityEvent>();
        
        public static void Publish(ERaceEvent racingEvent)
        {
            UnityEvent thisEvent;

            if (events.TryGetValue(racingEvent, out thisEvent))
            {
                thisEvent.Invoke();
            }
        }

        public static void Subscribe(ERaceEvent racingEvent, UnityAction listener)
        {
            UnityEvent thisEvent;

            if (events.TryGetValue(racingEvent, out thisEvent))
            {
                thisEvent.AddListener(listener);
            }
            else
            {
                thisEvent = new UnityEvent();
                thisEvent.AddListener(listener);
                events.Add(racingEvent, thisEvent);
            }
        }

        public static void Unsubscribe(ERaceEvent racingEvent, UnityAction listener)
        {
            UnityEvent thisEvent;

            if (events.TryGetValue(racingEvent, out thisEvent))
            {
                thisEvent.RemoveListener(listener);
            }
        }
    }
}