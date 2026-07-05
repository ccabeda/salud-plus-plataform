using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Users.Queries;

namespace Application.UseCases.Users.Handlers;

public class GetUserByIdQueryHandler : IGetUserByIdQueryHandler
{
    private readonly IRepositoryUserQuery _repositoryUserQuery;

    public GetUserByIdQueryHandler(IRepositoryUserQuery repositoryUserQuery)
    {
        _repositoryUserQuery = repositoryUserQuery;
    }

    public async Task<UserDetailResponse> Handle(GetUserByIdQuery query)
    {
        var user = await _repositoryUserQuery.GetById(query.Id);
        if (user is null)
        {
            throw new KeyNotFoundException("El usuario indicado no existe.");
        }

        if (query.RequesterClinicId.HasValue && user.ClinicId != query.RequesterClinicId.Value)
        {
            throw new KeyNotFoundException("El usuario indicado no existe.");
        }

        var role = await _repositoryUserQuery.GetRoleByUserId(user.Id);

        return new UserDetailResponse
        {
            Id = user.Id,
            ClinicId = user.ClinicId,
            Email = user.Email ?? string.Empty,
            Name = user.Name,
            Surname = user.Surname,
            PhoneNumber = user.PhoneNumber,
            Role = role ?? string.Empty,
            BirthDate = user.Patient?.BirthDate,
            HealthInsurance = user.Patient?.HealthInsurance,
            Points = user.Patient?.Points,
            Level = user.Patient?.Level,
            SpecialityId = user.Professional?.SpecialityId,
            ProfessionalId = user.Professional?.Id,
            Licence = user.Professional?.Licence
        };
    }
}
