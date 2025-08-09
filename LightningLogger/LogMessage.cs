using System.Buffers;

namespace LightningLogger
{
    public readonly struct LogMessage
    {
        public LogLevel Level { get; }
        public DateTime Timestamp { get; }
        public IMemoryOwner<char> BufferOwner { get; }
        public ReadOnlyMemory<char> Message { get; }
        public Exception? Exception { get; }

        public LogMessage(
            LogLevel level,
            IMemoryOwner<char> bufferOwner,
            int length,
            Exception? exception = null)
        {
            Level = level;
            Timestamp = DateTime.UtcNow;
            BufferOwner = bufferOwner;
            Message = bufferOwner.Memory.Slice(0, length);
            Exception = exception;
        }
    }
}
