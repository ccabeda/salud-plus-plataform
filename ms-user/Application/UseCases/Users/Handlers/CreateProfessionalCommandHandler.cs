using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.Services;
using Application.Services;
using Application.UseCases.Users.Commands;
using Domain.Constants;
using Domain.Entities;

namespace Application.UseCases.Users.Handlers;

public class CreateProfessionalCommandHandler : ICreateProfessionalCommandHandler
{
    private readonly UserCreationService _userCreationService;
    private readonly IRepositoryProfessionalCommand _repositoryProfessionalCommand;
    private readonly IRepositorySpecialityQuery _repositorySpecialityQuery;
    private readonly IProfessionalAgendaService _professionalAgendaService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProfessionalCommandHandler(
        UserCreationService userCreationService,
        IRepositoryProfessionalCommand repositoryProfessionalCommand,
        IRepositorySpecialityQuery repositorySpecialityQuery,
        IProfessionalAgendaService professionalAgendaService,
        IUnitOfWork unitOfWork)
    {
        _userCreationService = userCreationService;
        _repositoryProfessionalCommand = repositoryProfessionalCommand;
        _repositorySpecialityQuery = repositorySpecialityQuery;
        _professionalAgendaService = professionalAgendaService;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserCreatedByAdminResponse> Handle(CreateProfessionalCommand command)
    {
        ValidateProfessionalData(command);
        await ValidateSpecialityExists(command);

        await _unitOfWork.BeginTransactionAsync();

        User user;
        Professional professional;

        try
        {
            user = await _userCreationService.CreateUser(command, UserRoles.Professional);

            professional = new Professional
            {
                UserId = user.Id,
                SpecialityId = command.SpecialityId,
                Licence = command.Licence
            };

            await _repositoryProfessionalCommand.Create(professional);
            await _repositoryProfessionalCommand.Save();
            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }

        await _professionalAgendaService.CreateProfessionalAgenda(professional.Id, command.Agendas);

        return UserCreationService.MapUserCreatedResponse(user, UserRoles.Professional);
    }

    private static void ValidateProfessionalData(CreateProfessionalCommand command)
    {
        if (command.SpecialityId < 1)
        {
            throw new InvalidOperationException("La especialidad es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(command.Licence))
        {
            throw new InvalidOperationException("La licencia es obligatoria.");
        }

        if (command.Agendas.Count == 0)
        {
            throw new InvalidOperationException("La agenda del profesional es obligatoria.");
        }

        foreach (var agenda in command.Agendas)
        {
            if (string.IsNullOrWhiteSpace(agenda.WeekDay))
            {
                throw new InvalidOperationException("El dia de atencion es obligatorio.");
            }

            if (agenda.StartHour >= agenda.EndHour)
            {
                throw new InvalidOperationException("La hora de inicio de agenda debe ser menor a la hora de fin.");
            }
        }

        var agendasByDay = command.Agendas
            .GroupBy(agenda => agenda.WeekDay.Trim(), StringComparer.OrdinalIgnoreCase);

        foreach (var dayGroup in agendasByDay)
        {
            var orderedAgendas = dayGroup
                .OrderBy(agenda => agenda.StartHour)
                .ToList();

            for (var i = 1; i < orderedAgendas.Count; i++)
            {
                if (orderedAgendas[i].StartHour < orderedAgendas[i - 1].EndHour)
                {
                    throw new InvalidOperationException("Las agendas del profesional no pueden solaparse.");
                }
            }
        }
    }

    private async Task ValidateSpecialityExists(CreateProfessionalCommand command)
    {
        var specialityExists = await _repositorySpecialityQuery.Exists(command.SpecialityId);
        if (!specialityExists)
        {
            throw new KeyNotFoundException("La especialidad indicada no existe.");
        }
    }
}

