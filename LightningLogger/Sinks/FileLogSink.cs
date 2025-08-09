namespace LightningLogger.Sinks
{
    public  class FileLogSink : ILogSink, IDisposable
    {
        private readonly object _lock = new object();
        private readonly StreamWriter _writer;

        public FileLogSink(string filePath, bool append = true)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));

            var dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            _writer = new StreamWriter(filePath, append) { AutoFlush = true };
        }

        public void Write(LogMessage message)
        {
            try
            {
                var text = new string(message.BufferOwner.Memory.Span.Slice(0, message.Message.Length));

                lock (_lock)
                {
                    _writer.WriteLine($"[{message.Timestamp:yyyy-MM-dd HH:mm:ss}] [{message.Level}] {text}");
                }
            }
            finally
            {
                message.BufferOwner.Dispose();
            }
        }

        public void Dispose() => _writer?.Dispose();

    }
}
