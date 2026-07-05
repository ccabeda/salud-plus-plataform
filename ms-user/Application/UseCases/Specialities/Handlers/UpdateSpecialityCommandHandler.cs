using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Specialities.Commands;

namespace Application.UseCases.Specialities.Handlers;

public class UpdateSpecialityCommandHandler : IUpdateSpecialityCommandHandler
{
    private readonly IRepositoryDisciplineQuery _repositoryDisciplineQuery;
    private readonly IRepositorySpecialityCommand _repositorySpecialityCommand;
    private readonly IRepositorySpecialityQuery _repositorySpecialityQuery;

    public UpdateSpecialityCommandHandler(
        IRepositoryDisciplineQuery repositoryDisciplineQuery,
        IRepositorySpecialityCommand repositorySpecialityCommand,
        IRepositorySpecialityQuery repositorySpecialityQuery)
    {
        _repositoryDisciplineQuery = repositoryDisciplineQuery;
        _repositorySpecialityCommand = repositorySpecialityCommand;
        _repositorySpecialityQuery = repositorySpecialityQuery;
    }

    public async Task<SpecialityResponse> Handle(UpdateSpecialityCommand command)
    {
        ValidateSpecialityData(command);

        var speciality = await _repositorySpecialityQuery.GetById(command.Id);
        if (speciality is null)
        {
            throw new KeyNotFoundException("La especialidad indicada no existe.");
        }

        var discipline = await _repositoryDisciplineQuery.GetById(command.DisciplineId);
        if (discipline is null)
        {
            throw new KeyNotFoundException("La disciplina indicada no existe.");
        }

        speciality.DisciplineId = command.DisciplineId;
        speciality.Name = command.Name;
        speciality.Description = command.Description;

        await _repositorySpecialityCommand.Update(speciality);
        await _repositorySpecialityCommand.Save();

        return new SpecialityResponse
        {
            Id = speciality.Id,
            DisciplineId = speciality.DisciplineId,
            Name = speciality.Name,
            Description = speciality.Description,
            Price = speciality.Price
        };
    }

    private static void ValidateSpecialityData(UpdateSpecialityCommand command)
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
