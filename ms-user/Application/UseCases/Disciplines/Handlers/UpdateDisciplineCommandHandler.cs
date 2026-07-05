using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Disciplines.Commands;

namespace Application.UseCases.Disciplines.Handlers;

public class UpdateDisciplineCommandHandler : IUpdateDisciplineCommandHandler
{
    private readonly IRepositoryDisciplineCommand _repositoryDisciplineCommand;
    private readonly IRepositoryDisciplineQuery _repositoryDisciplineQuery;

    public UpdateDisciplineCommandHandler(
        IRepositoryDisciplineCommand repositoryDisciplineCommand,
        IRepositoryDisciplineQuery repositoryDisciplineQuery)
    {
        _repositoryDisciplineCommand = repositoryDisciplineCommand;
        _repositoryDisciplineQuery = repositoryDisciplineQuery;
    }

    public async Task<DisciplineResponse> Handle(UpdateDisciplineCommand command)
    {
        ValidateDisciplineData(command);

        var discipline = await _repositoryDisciplineQuery.GetById(command.Id);
        if (discipline is null)
        {
            throw new KeyNotFoundException("La disciplina indicada no existe.");
        }

        discipline.Name = command.Name;
        discipline.Description = command.Description;

        _repositoryDisciplineCommand.Update(discipline);
        await _repositoryDisciplineCommand.Save();

        return new DisciplineResponse
        {
            Id = discipline.Id,
            Name = discipline.Name,
            Description = discipline.Description
        };
    }

    private static void ValidateDisciplineData(UpdateDisciplineCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new InvalidOperationException("El nombre de la disciplina es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(command.Description))
        {
            throw new InvalidOperationException("La descripcion de la disciplina es obligatoria.");
        }
    }
}
