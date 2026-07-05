using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Specialities.Commands;

namespace Application.UseCases.Specialities.Handlers;

public class DeleteSpecialityCommandHandler : IDeleteSpecialityCommandHandler
{
    private readonly IRepositorySpecialityCommand _repositorySpecialityCommand;
    private readonly IRepositorySpecialityQuery _repositorySpecialityQuery;

    public DeleteSpecialityCommandHandler(
        IRepositorySpecialityCommand repositorySpecialityCommand,
        IRepositorySpecialityQuery repositorySpecialityQuery)
    {
        _repositorySpecialityCommand = repositorySpecialityCommand;
        _repositorySpecialityQuery = repositorySpecialityQuery;
    }

    public async Task Handle(DeleteSpecialityCommand command)
    {
        var speciality = await _repositorySpecialityQuery.GetById(command.Id);
        if (speciality is null)
        {
            throw new KeyNotFoundException("La especialidad indicada no existe.");
        }

        var hasProfessionals = await _repositorySpecialityQuery.HasProfessionals(command.Id);
        if (hasProfessionals)
        {
            throw new InvalidOperationException("No se puede eliminar una especialidad con profesionales asociados.");
        }

        _repositorySpecialityCommand.Delete(speciality);
        await _repositorySpecialityCommand.Save();
    }
}
