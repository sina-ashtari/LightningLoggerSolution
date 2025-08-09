namespace LightningLogger.Sinks
{
    public interface ILogSink
    {
        void Write(LogMessage message);
    }
}
