using SeungHoon.Event;
using UnityEngine;

namespace SeungHoon.Core
{
    /// <summary>
    /// Manager client and event in the game.
    /// </summary>
    class ClientManager: IManager
    {
        public void InitManager()
        {
            PublishReadyEvent();
        }

        public void UpdateManager() 
        {
            
        }

        public void PublishPauseEvent()
        {
            RaceEventBus.Publish(Util.ERaceEvent.Pause);
        }

        public void PublishReadyEvent()
        {
            RaceEventBus.Publish(Util.ERaceEvent.Ready);
        }

        public void PublishResumeEvent()
        {
            RaceEventBus.Publish(Util.ERaceEvent.Resume);
        }

        public void PublishFinishEvent()
        {
            RaceEventBus.Publish(Util.ERaceEvent.Finish);
        }
    }
}