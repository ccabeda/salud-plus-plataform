using Domain.Entities;

namespace Application.Interfaces.IRepository.IQuery
{
    public interface IRepositoryAttachedFileQuery
    {
        public Task<List<AttachedFile>> GetAllBySessionIdAsync(Guid sessionId, CancellationToken ct = default);
    }
}
