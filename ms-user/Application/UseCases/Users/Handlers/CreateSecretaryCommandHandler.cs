using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces;
using Application.Services;
using Application.UseCases.Users.Commands;
using Domain.Constants;

namespace Application.UseCases.Users.Handlers;

public class CreateSecretaryCommandHandler : ICreateSecretaryCommandHandler
{
    private readonly UserCreationService _userCreationService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSecretaryCommandHandler(UserCreationService userCreationService, IUnitOfWork unitOfWork)
    {
        _userCreationService = userCreationService;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserCreatedByAdminResponse> Handle(CreateSecretaryCommand command)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var user = await _userCreationService.CreateUser(command, UserRoles.Secretary);
            await _unitOfWork.CommitTransactionAsync();

            return UserCreationService.MapUserCreatedResponse(user, UserRoles.Secretary);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}
