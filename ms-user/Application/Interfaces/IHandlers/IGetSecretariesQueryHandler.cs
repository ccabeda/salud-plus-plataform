using Application.DTOs;

namespace Application.Interfaces.IHandlers
{
    public interface IGetSecretariesQueryHandler
    {
        public Task<List<UserDetailResponse>> HandleAsync(int clinicId , CancellationToken ct = default);
    }
}
