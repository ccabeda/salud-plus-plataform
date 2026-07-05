using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Specialities.Commands;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;


namespace Application.UseCases.Specialities.Handlers;

public class UpdateSpecialityPriceByIdCommandHandler: IUpdateSpecialityPriceByIdCommandHandler
{
    private readonly IRepositorySpecialityCommand _repositorySpecialityCommand;
    private readonly IRepositorySpecialityQuery _repositorySpecialityQuery;

    public UpdateSpecialityPriceByIdCommandHandler(
    
    IRepositorySpecialityCommand repositorySpecialityCommand,
    IRepositorySpecialityQuery repositorySpecialityQuery)
    {
        _repositorySpecialityCommand = repositorySpecialityCommand;
        _repositorySpecialityQuery = repositorySpecialityQuery;
    }


    public async Task<SpecialityResponse> Handle(UpdateSpecialityPriceByIdCommand command)
    {
      //  ValidateSpecialityData(command);

    var speciality = await _repositorySpecialityQuery.GetById(command.Id);

        if (speciality is null)
        {
            throw new KeyNotFoundException("La especialidad indicada no existe.");
        }

        speciality.Price = command.Price;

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
    

    private static void ValidateSpecialityData(UpdateSpecialityPriceByIdCommand command)
    {
        if (command.Id <= 0)
        {
            throw new InvalidOperationException("El ID de la especialidad es obligatorio.");
        }
        if (command.Price < 0)
        {
            throw new InvalidOperationException("El precio de la especialidad no puede ser negativo.");
        }
    }
}
