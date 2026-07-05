using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.IRepository.IQuery;

public interface IRepositoryUserQuery
{
    Task<User?> GetById(int id);
    Task<string?> GetRoleByUserId(int userId);
    Task<PagedResultResponse<UserListItemResponse>> GetUsers(string? name, string? email, string? role, int? specialityId, int? clinicId, bool includeServiceAccounts, int page, int pageSize);

    public Task<List<User?>> GetSecretariesByClinicId(int clinicId, CancellationToken ct = default);
}
