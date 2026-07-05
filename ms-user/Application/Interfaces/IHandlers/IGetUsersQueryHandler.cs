using Application.DTOs;
using Application.UseCases.Users.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetUsersQueryHandler
{
    Task<PagedResultResponse<UserListItemResponse>> Handle(GetUsersQuery query);
}
