using Application.DTOs;
using Application.UseCases.Users.Queries;

namespace Application.Interfaces.IHandlers;

public interface IGetUserByIdQueryHandler
{
    Task<UserDetailResponse> Handle(GetUserByIdQuery query);
}
