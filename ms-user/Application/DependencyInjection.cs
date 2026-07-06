using Application.Interfaces.IHandlers;
using Application.Services;
using Application.UseCases.Disciplines.Handlers;
using Application.UseCases.Patients.Handlers;
using Application.UseCases.Professionals.Handlers;
using Application.UseCases.Specialities.Handlers;
using Application.UseCases.Users.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<UserCreationService>();
        services.AddScoped<ICreateAdminCommandHandler, CreateAdminCommandHandler>();
        services.AddScoped<ICreateSecretaryCommandHandler, CreateSecretaryCommandHandler>();
        services.AddScoped<ICreateProfessionalCommandHandler, CreateProfessionalCommandHandler>();
        services.AddScoped<IGetUserByIdQueryHandler, GetUserByIdQueryHandler>();
        services.AddScoped<IDeleteUserCommandHandler, DeleteUserCommandHandler>();
        services.AddScoped<IGetUsersQueryHandler, GetUsersQueryHandler>();
        services.AddScoped<IRegisterPatientCommandHandler, RegisterPatientCommandHandler>();
        services.AddScoped<IGetPatientByIdQueryHandler, GetPatientByIdQueryHandler>();
        services.AddScoped<IGetPatientPointsByUserIdQueryHandler, GetPatientPointsByUserIdQueryHandler>();
        services.AddScoped<IGetPatientsByIdQueryHandler, GetPatientsByIdQueryHandler>();
        services.AddScoped<ICreatePatientCommandHandler, CreatePatientCommandHandler>();
        services.AddScoped<IUpdatePatientHandler, UpdatePatientHandler>();
        services.AddScoped<IUpdatePatientPointsByUserIdCommandHandler, UpdatePatientPointsByUserIdCommandHandler>();
        services.AddScoped<IUpdateUserByAdminHandler, UpdateUserByAdminHandler>();
        services.AddScoped<IUpdateCurrentUserHandler, UpdateCurrentUserHandler>();
        services.AddScoped<ILoginCommandHandler, LoginCommandHandler>();
        services.AddScoped<ICreateDisciplineCommandHandler, CreateDisciplineCommandHandler>();
        services.AddScoped<IGetDisciplineByIdQueryHandler, GetDisciplineByIdQueryHandler>();
        services.AddScoped<IDeleteDisciplineCommandHandler, DeleteDisciplineCommandHandler>();
        services.AddScoped<IUpdateDisciplineCommandHandler, UpdateDisciplineCommandHandler>();
        services.AddScoped<IGetDisciplinesQueryHandler, GetDisciplinesQueryHandler>();
        services.AddScoped<ICreateSpecialityCommandHandler, CreateSpecialityCommandHandler>();
        services.AddScoped<IGetSpecialityByIdQueryHandler, GetSpecialityByIdQueryHandler>();
        services.AddScoped<IUpdateSpecialityPriceByIdCommandHandler, UpdateSpecialityPriceByIdCommandHandler>();
        services.AddScoped<IDeleteSpecialityCommandHandler, DeleteSpecialityCommandHandler>();
        services.AddScoped<IUpdateSpecialityCommandHandler, UpdateSpecialityCommandHandler>();
        services.AddScoped<IGetSpecialitiesQueryHandler, GetSpecialitiesQueryHandler>();
        services.AddScoped<IGetProfessionalIdsByDisciplineQueryHandler, GetProfessionalIdsByDisciplineQueryHandler>();
        services.AddScoped<IGetProfessionalByIdQueryHandler, GetProfessionalByIdQueryHandler>();
        services.AddScoped<IGetProfessionalSpecialityPriceByIdQueryHandler, GetProfessionalSpecialityPriceByIdQueryHandler>();
        services.AddScoped<IGetPatientsDetailsByIdsQueryHandler, GetPatientsDetailsByIdsQueryHandler>();
        services.AddScoped<IGetProfessionalsDetailsByIdsQueryHandler, GetProfessionalsDetailsByIdsQueryHandler>();
        services.AddScoped<IGetSecretariesQueryHandler, GetSecretariesQueryHandler>();
        services.AddScoped<IUpdatePatientsPointsByUserIdsCommandHandler, UpdatePatientsPointsByUserIdsCommandHandler>();

        return services;
    }
}
