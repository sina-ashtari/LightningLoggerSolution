using LightningLogger.Sinks;

namespace LightningLogger
{
    public sealed class LoggerOptions
    {
        public LogLevel MinimumLevel { get; set; } = LogLevel.Info;
        public List<ILogSink> Sinks { get; set; } = new();
    }
}
