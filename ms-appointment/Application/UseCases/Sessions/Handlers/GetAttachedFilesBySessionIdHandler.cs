using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;

namespace Application.UseCases.Sessions.Handlers
{
    public class GetAttachedFilesBySessionIdHandler : IGetAttachedFilesBySessionIdHandler
    {
        private readonly IRepositoryAttachedFileQuery _repositoryAttachedFileQuery;
        public GetAttachedFilesBySessionIdHandler(IRepositoryAttachedFileQuery repositoryAttachedFileQuery) 
        {
            _repositoryAttachedFileQuery = repositoryAttachedFileQuery;
        }

        public async Task<List<AttachedFileDto>?> HandleAsync(Guid sessionId, CancellationToken ct = default)
        {
            var attachedFiles = await _repositoryAttachedFileQuery.GetAllBySessionIdAsync(sessionId, ct);

            var response = attachedFiles.Select(a => new AttachedFileDto 
            {
                Bytes = a.Bytes,
                ContentType = a.ContentType,
            }).ToList();

           return response;
        }
    }
}
