namespace SeungHoon.Util
{
    public enum EState
    {
        Idle,
        Acceleration,
        Deceleration,
    }

    public enum ERaceEvent
    {
        Ready,
        Pause,
        Resume,
        Finish
    }
}