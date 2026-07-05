using Application.DTOs;
using Application.UseCases.Users.Commands;

namespace Application.Interfaces.IHandlers;

public interface ICreateProfessionalCommandHandler
{
    Task<UserCreatedByAdminResponse> Handle(CreateProfessionalCommand command);
}
