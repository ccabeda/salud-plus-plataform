using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Specialities.Commands;
using Domain.Entities;

namespace Application.UseCases.Specialities.Handlers;

public class CreateSpecialityCommandHandler : ICreateSpecialityCommandHandler
{
    private readonly IRepositoryDisciplineQuery _repositoryDisciplineQuery;
    private readonly IRepositorySpecialityCommand _repositorySpecialityCommand;

    public CreateSpecialityCommandHandler(
        IRepositoryDisciplineQuery repositoryDisciplineQuery,
        IRepositorySpecialityCommand repositorySpecialityCommand)
    {
        _repositoryDisciplineQuery = repositoryDisciplineQuery;
        _repositorySpecialityCommand = repositorySpecialityCommand;
    }

    public async Task<SpecialityResponse> Handle(CreateSpecialityCommand command)
    {
        ValidateSpecialityData(command);

        var discipline = await _repositoryDisciplineQuery.GetById(command.DisciplineId);
        if (discipline is null)
        {
            throw new KeyNotFoundException("La disciplina indicada no existe.");
        }

        var speciality = new Speciality
        {
            DisciplineId = command.DisciplineId,
            Name = command.Name,
            Description = command.Description
        };

        await _repositorySpecialityCommand.Create(speciality);
        await _repositorySpecialityCommand.Save();

        return new SpecialityResponse
        {
            Id = speciality.Id,
            DisciplineId = speciality.DisciplineId,
            Name = speciality.Name,
            Description = speciality.Description
        };
    }

    private static void ValidateSpecialityData(CreateSpecialityCommand command)
    {
        if (command.DisciplineId < 1)
        {
            throw new InvalidOperationException("La disciplina es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new InvalidOperationException("El nombre de la especialidad es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(command.Description))
        {
            throw new InvalidOperationException("La descripcion de la especialidad es obligatoria.");
        }
    }
}
