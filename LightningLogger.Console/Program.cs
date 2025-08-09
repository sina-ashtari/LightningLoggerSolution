using LightningLogger.Sinks;

namespace LightningLogger.Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var logger = new Logger(new LoggerOptions
            {
                MinimumLevel = LogLevel.Debug,
                Sinks = new List<ILogSink>
    {
        new ConsoleLogSink(),
        new FileLogSink("logs/app.log")
    }
            });

            logger.Log(LogLevel.Critical, "Hello from {0}!", "Logger");
            logger.Log(LogLevel.Error, "An error occurred.");
            
        }
    }
}
