

namespace Application.Interfaces.IHandler
{
    public interface IMarkTodayAppointmentsAsAssistedHandler
    {
        public Task<string> HandleAsync(int userId, CancellationToken ct);
    }
}
