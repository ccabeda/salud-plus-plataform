using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Domain.Constants;

namespace Application.UseCases.Users.Handlers
{
    public class GetSecretariesQueryHandler : IGetSecretariesQueryHandler
    {
        private readonly IRepositoryUserQuery _repositoryUserQuey;
        public GetSecretariesQueryHandler(IRepositoryUserQuery repositoryUserQuey)
        {
            _repositoryUserQuey = repositoryUserQuey;
        }
        public async Task<List<UserDetailResponse>> HandleAsync(int clinicId, CancellationToken ct = default)
        {
            var secretaries = await _repositoryUserQuey.GetSecretariesByClinicId(clinicId, ct);

            return secretaries.Select(s => 
                new UserDetailResponse 
                {
                     Id = s.Id,
                     ClinicId = s.ClinicId,
                     Email = s.Email ?? string.Empty,
                     Name = s.Name,
                     Surname = s.Surname,
                     Role = UserRoles.Secretary,
                }).ToList();
        }
    }
}
