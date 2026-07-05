using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.UseCases.Disciplines.Commands;
using Domain.Entities;

namespace Application.UseCases.Disciplines.Handlers;

public class CreateDisciplineCommandHandler : ICreateDisciplineCommandHandler
{
    private readonly IRepositoryDisciplineCommand _repositoryDisciplineCommand;

    public CreateDisciplineCommandHandler(IRepositoryDisciplineCommand repositoryDisciplineCommand)
    {
        _repositoryDisciplineCommand = repositoryDisciplineCommand;
    }

    public async Task<DisciplineResponse> Handle(CreateDisciplineCommand command)
    {
        ValidateDisciplineData(command);

        var discipline = new Discipline
        {
            Name = command.Name,
            Description = command.Description
        };

        await _repositoryDisciplineCommand.Create(discipline);
        await _repositoryDisciplineCommand.Save();

        return new DisciplineResponse
        {
            Id = discipline.Id,
            Name = discipline.Name,
            Description = discipline.Description
        };
    }

    private static void ValidateDisciplineData(CreateDisciplineCommand command)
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
