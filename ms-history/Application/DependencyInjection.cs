using Application.Interfaces.Handlers.AuditLogs;
using Application.Interfaces.Handlers.Exercises;
using Application.Interfaces.Handlers.MedicalHistories;
using Application.UseCases.AuditLogs.Handlers;
using Application.UseCases.Exercises.Handlers;
using Application.UseCases.MedicalHistories.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateAuditLogCommandHandler, CreateAuditLogCommandHandler>();
        services.AddScoped<IBulkCreateAuditLogsCommandHandler, BulkCreateAuditLogsCommandHandler>();
        services.AddScoped<IGetAuditLogByIdQueryHandler, GetAuditLogByIdQueryHandler>();
        services.AddScoped<IGetAuditLogByPatientIdQueryHandler, GetAuditLogByPatientIdQueryHandler>();
        services.AddScoped<IGetAllAuditLogQueryHandler, GetAllAuditLogQueryHandler>();
        services.AddScoped<IGetPagedAuditLogsQueryHandler, GetPagedAuditLogsQueryHandler>();
        services.AddScoped<IGetMonthlyPatientAffiliationsCountQueryHandler, GetMonthlyPatientAffiliationsCountQueryHandler>();

        services.AddScoped<ICreateExerciseCommandHandler, CreateExerciseCommandHandler>();
        services.AddScoped<IGetExerciseByIdQueryHandler, GetExerciseByIdQueryHandler>();
        services.AddScoped<IGetAllExerciseQueryHandler, GetAllExerciseQueryHandler>();
        services.AddScoped<IUpdateExerciseCommandHandler, UpdateExerciseCommandHandler>();
        services.AddScoped<IDeleteExerciseCommandHandler, DeleteExerciseCommandHandler>();

        services.AddScoped<ICreateMedicalHistoryCommandHandler, CreateMedicalHistoryCommandHandler>();
        services.AddScoped<IGetMedicalHistoryByIdQueryHandler, GetMedicalHistoryByIdQueryHandler>();
        services.AddScoped<IGetMedicalHistoryByPatientIdQueryHandler, GetMedicalHistoryByPatientIdQueryHandler>();
        services.AddScoped<IGetPendingExerciseByPatientIdQueryHandler, GetPendingExerciseByPatientIdQueryHandler>();
        services.AddScoped<IGetCompletedExercisesByPatientIdQueryHandler, GetCompletedExercisesByPatientIdQueryHandler>();
        services.AddScoped<IGetAbandonmentCountByMonthQueryHandler, GetAbandonmentCountByMonthQueryHandler>();
        services.AddScoped<IGetAllMedicalHistoryQueryHandler, GetAllMedicalHistoryQueryHandler>();
        services.AddScoped<IUpdateMedicalHistoryCommandHandler, UpdateMedicalHistoryCommandHandler>();
        services.AddScoped<IDeleteMedicalHistoryCommandHandler, DeleteMedicalHistoryCommandHandler>();
        services.AddScoped<ICompleteMedicalHistoryExerciseCommandHandler, CompleteMedicalHistoryExerciseCommandHandler>();

        return services;
    }
}
