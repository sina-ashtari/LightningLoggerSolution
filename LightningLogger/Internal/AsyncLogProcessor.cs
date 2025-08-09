using System.Threading.Channels;
using LightningLogger.Sinks;

namespace LightningLogger.Internal
{
    internal sealed class AsyncLogProcessor : IDisposable
    {
        private readonly Channel<LogMessage> _channel;
        private readonly List<ILogSink> _sinks;
        private readonly CancellationTokenSource _cts;
        private readonly Task _processingTask;

        public AsyncLogProcessor(List<ILogSink> sinks, int capacity = 10_000)
        {
            _sinks = sinks;
            _cts = new CancellationTokenSource();

            _channel = Channel.CreateBounded<LogMessage>(new BoundedChannelOptions(capacity)
            {
                FullMode = BoundedChannelFullMode.DropWrite
            });

            _processingTask = Task.Run(ProcessAsync);
        }

        public bool TryWrite(LogMessage message) => _channel.Writer.TryWrite(message);

        private async Task ProcessAsync()
        {
            try
            {
                await foreach (var message in _channel.Reader.ReadAllAsync(_cts.Token))
                {
                    foreach (var sink in _sinks)
                        sink.Write(message);
                }
            }
            catch (OperationCanceledException) { }
        }

        public void Dispose()
        {
            _cts.Cancel();
            _processingTask.Wait();
        }
    }
}
