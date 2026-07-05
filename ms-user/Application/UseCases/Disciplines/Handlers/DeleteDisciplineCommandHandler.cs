using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Disciplines.Commands;

namespace Application.UseCases.Disciplines.Handlers;

public class DeleteDisciplineCommandHandler : IDeleteDisciplineCommandHandler
{
    private readonly IRepositoryDisciplineCommand _repositoryDisciplineCommand;
    private readonly IRepositoryDisciplineQuery _repositoryDisciplineQuery;

    public DeleteDisciplineCommandHandler(
        IRepositoryDisciplineCommand repositoryDisciplineCommand,
        IRepositoryDisciplineQuery repositoryDisciplineQuery)
    {
        _repositoryDisciplineCommand = repositoryDisciplineCommand;
        _repositoryDisciplineQuery = repositoryDisciplineQuery;
    }

    public async Task Handle(DeleteDisciplineCommand command)
    {
        var discipline = await _repositoryDisciplineQuery.GetById(command.Id);
        if (discipline is null)
        {
            throw new KeyNotFoundException("La disciplina indicada no existe.");
        }

        var hasSpecialities = await _repositoryDisciplineQuery.HasSpecialities(command.Id);
        if (hasSpecialities)
        {
            throw new InvalidOperationException("No se puede eliminar una disciplina con especialidades asociadas.");
        }

        _repositoryDisciplineCommand.Delete(discipline);
        await _repositoryDisciplineCommand.Save();
    }
}
