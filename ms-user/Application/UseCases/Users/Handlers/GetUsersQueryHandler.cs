using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Users.Queries;
using Domain.Constants;

namespace Application.UseCases.Users.Handlers;

public class GetUsersQueryHandler : IGetUsersQueryHandler
{
    private readonly IRepositoryUserQuery _repositoryUserQuery;

    public GetUsersQueryHandler(IRepositoryUserQuery repositoryUserQuery)
    {
        _repositoryUserQuery = repositoryUserQuery;
    }

    public async Task<PagedResultResponse<UserListItemResponse>> Handle(GetUsersQuery query)
    {
        ValidatePagination(query);
        var role = ResolveRole(query.Role);

        return await _repositoryUserQuery.GetUsers(query.Name, query.Email, role, query.SpecialityId, query.ClinicId, query.IncludeServiceAccounts, query.Page, query.PageSize);
    }

    private static void ValidatePagination(GetUsersQuery query)
    {
        if (query.Page < 1)
        {
            throw new InvalidOperationException("La pagina debe ser mayor o igual a 1.");
        }

        if (query.PageSize < 1)
        {
            throw new InvalidOperationException("El pageSize debe ser mayor o igual a 1.");
        }
    }

    private static string? ResolveRole(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return null;
        }

        if (string.Equals(role, UserRoles.Admin, StringComparison.OrdinalIgnoreCase))
        {
            return UserRoles.Admin;
        }

        if (string.Equals(role, UserRoles.Patient, StringComparison.OrdinalIgnoreCase))
        {
            return UserRoles.Patient;
        }

        if (string.Equals(role, UserRoles.Professional, StringComparison.OrdinalIgnoreCase))
        {
            return UserRoles.Professional;
        }

        if (string.Equals(role, UserRoles.Secretary, StringComparison.OrdinalIgnoreCase))
        {
            return UserRoles.Secretary;
        }

        throw new InvalidOperationException("El rol debe ser Admin, Patient, Professional o Secretary.");
    }
}
