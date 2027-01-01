using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Goblin.Contracts;

namespace Goblin.Runtime;

public sealed partial class LocalMatch
{
    private sealed class Subscription(object gate, Seat seat, WriterBindingId? writer) : SubscriptionHandle
    {
        // Reserve one slot for the terminal item, including when the subscriber has fallen behind.
        private readonly Channel<StreamItem> channel = Channel.CreateBounded<StreamItem>(SubscriberCapacity + 1);
        private int pending;
        private int reading;
        private bool closed;

        public void Push(StreamItem item, WriterBindingId? replacedWriter = null)
        {
            if (pending == SubscriberCapacity)
            {
                End(StreamEndReason.ResyncRequired);
                return;
            }

            if (replacedWriter is not null && replacedWriter == writer && item is StreamItem.StatusCase(var update))
                item = new StreamItem.StatusCase(update with { Status = update.Status with { Writer = WriterStatus.Replaced } });

            channel.Writer.TryWrite(item);
            pending++;
        }

        public void End(StreamEndReason reason)
        {
            channel.Writer.TryWrite(new StreamItem.EndCase(reason));
            Close();
        }

        private void Close()
        {
            closed = true;
            seat.Subscribers.Remove(this);
            channel.Writer.TryComplete();
        }

        public override async IAsyncEnumerable<StreamItem> ReadAllAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (Interlocked.Exchange(ref reading, 1) != 0)
                throw new InvalidOperationException("A subscription has one reader.");

            try
            {
                await foreach (var item in channel.Reader.ReadAllAsync(cancellationToken))
                {
                    if (item is not StreamItem.EndCase)
                    {
                        lock (gate)
                            pending--;
                    }
                    yield return item;
                }
            }
            finally
            {
                await DisposeAsync();
            }
        }

        public override ValueTask DisposeAsync()
        {
            lock (gate)
            {
                if (!closed)
                    End(StreamEndReason.Disposed);
            }
            return ValueTask.CompletedTask;
        }
    }
}
