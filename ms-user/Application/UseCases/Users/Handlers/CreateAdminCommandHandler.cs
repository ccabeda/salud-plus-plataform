using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces;
using Application.Services;
using Application.UseCases.Users.Commands;
using Domain.Constants;

namespace Application.UseCases.Users.Handlers;

public class CreateAdminCommandHandler : ICreateAdminCommandHandler
{
    private readonly UserCreationService _userCreationService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAdminCommandHandler(UserCreationService userCreationService, IUnitOfWork unitOfWork)
    {
        _userCreationService = userCreationService;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserCreatedByAdminResponse> Handle(CreateAdminCommand command)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var user = await _userCreationService.CreateUser(command, UserRoles.Admin);
            await _unitOfWork.CommitTransactionAsync();

            return UserCreationService.MapUserCreatedResponse(user, UserRoles.Admin);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}
