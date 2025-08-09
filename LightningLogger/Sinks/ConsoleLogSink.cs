namespace LightningLogger.Sinks
{
    public sealed class ConsoleLogSink : ILogSink
    {
        public void Write(LogMessage message)
        {
            try
            {
                
                var text = new string(message.BufferOwner.Memory.Span.Slice(0, message.Message.Length));

                Console.WriteLine($"[{message.Timestamp:yyyy-MM-dd HH:mm:ss}] [{message.Level}] {text}");
            }
            finally
            {
                
                message.BufferOwner.Dispose();
            }
        }
    }
}
