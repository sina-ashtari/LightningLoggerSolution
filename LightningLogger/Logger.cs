using System.Buffers;
using LightningLogger.Formatting;
using LightningLogger.Internal;

namespace LightningLogger
{
    public sealed class Logger : IDisposable
    {
        private readonly LoggerOptions _options;
        private readonly AsyncLogProcessor _processor;

        public Logger(LoggerOptions options)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _processor = new AsyncLogProcessor(options.Sinks);
        }

        public void Dispose() => _processor.Dispose();

        public void Log(LogLevel level, string message)
        {
            if (level < _options.MinimumLevel)
                return;

            var pool = MemoryPool<char>.Shared;
            var owner = pool.Rent(message.Length); 
            message.AsSpan().CopyTo(owner.Memory.Span);

            var logMessage = new LogMessage(level, owner, message.Length);
            _processor.TryWrite(logMessage);
        }

        public void Log(LogLevel level, string template, params object[] args)
        {
            if (level < _options.MinimumLevel)
                return;

            var pool = MemoryPool<char>.Shared;
            var owner = pool.Rent(1024); 

            int length = TemplateParser.Format(owner.Memory.Span, template, args);

            var logMessage = new LogMessage(level, owner, length);
            _processor.TryWrite(logMessage);
        }
    }
}
