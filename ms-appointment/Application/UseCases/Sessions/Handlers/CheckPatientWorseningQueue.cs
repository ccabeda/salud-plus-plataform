using Application.UseCases.Sessions.Commands;
using System.Threading.Channels;

namespace Application.UseCases.Sessions.Handlers
{
    public class CheckPatientWorseningQueue
    {
        private readonly Channel<CheckPatientEvolutionCommand> _queue;

        public CheckPatientWorseningQueue()
        {
            _queue = Channel.CreateUnbounded<CheckPatientEvolutionCommand>();
        }

        public async ValueTask AddCheckAsync(CheckPatientEvolutionCommand command, CancellationToken ct = default)
        {
            await _queue.Writer.WriteAsync(command, ct);
        }

        public IAsyncEnumerable<CheckPatientEvolutionCommand> ReadAllQueue(CancellationToken ct = default)
        {
            return _queue.Reader.ReadAllAsync(ct);
        }
    }
}
