using Application.Interfaces.IHandler;
using Application.UseCases.Agendas.Handlers;
using Application.UseCases.Appointments.Handlers;
using Application.UseCases.Sessions.Handlers;
using Application.UseCases.Sessions.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateProfessionalAgendaHandler, CreateProfessionalAgendaHandler>();
        services.AddScoped<IGetAgendaTotalHandler, GetAgendaTotalHandler>();
        services.AddScoped<IGetAgendaByProfessionalIdHandler, GetAgendaByProfessionalIdHandler>();

        services.AddScoped<ICreateAppointmentHandler, CreateAppointmentHandler>();
        services.AddScoped<IMarkAppointmentAssistanceHandler, MarkAppointmentAssistanceHandler>();
        services.AddScoped<IGetActiveAppointmentsByPatientHandler, GetActiveAppointmentsByPatientHandler>();
        services.AddScoped<IGetActiveAppointmentsByProfessionalHandler, GetActiveAppointmentsByProfessionalHandler>();
        services.AddScoped<IGetAppointmentsByPatientAndDisciplineHandler, GetAppointmentsByPatientAndDisciplineHandler>();
        services.AddScoped<IGetTodayAppointmentsByProfessionalHandler, GetTodayAppointmentsByProfessionalHandler>();
        services.AddScoped<IGetNextAppointmentByPatientHandler, GetNextAppointmentByPatientHandler>();
        services.AddScoped<IGetNextAppointmentsByListPatientsIdsHandler, GetNextAppointmentsByListPatientsIdsHandler>();
        services.AddScoped<IDeleteAppointmentHandler, DeleteAppointmentHandler>();
        services.AddScoped<IRescheduleAppointmentHandler, RescheduleAppointmentHandler>();
        services.AddScoped<IGetAllActiveAppointmentsByDisciplineHandler, GetAllActiveAppointmentsByDisciplineHandler>();
        services.AddScoped<IGenerateAlertHandler, GenerateAlertHandler>();
        services.AddScoped<ICreateSpecialAppointmentHandler, CreateSpecialAppointmentHandler>();
        services.AddScoped<IGetSpecialAppointmentsByProfessionalHandler, GetSpecialAppointmentsByProfessionalHandler>();
        services.AddScoped<IGetMonthlyProfessionalAppointmentsHandler, GetMonthlyProfessionalAppointmentsHandler>();
        services.AddScoped<IMarkTodayAppointmentsAsAssistedHandler, MarkTodayAppointmentsAsAssistedHandler>();
        services.AddScoped<IGetMonthlyAppointmentAssistanceCountHandler, GetMonthlyAppointmentAssistanceCountHandler>();
        services.AddScoped<IGetAppointmentPaymentHandler, GetAppointmentPaymentHandler>();
        services.AddScoped<IMarkAppointmentPaidHandler, MarkAppointmentPaidHandler>();

        services.AddScoped<ICreateKinesiologySessionHandler, CreateKinesiologySessionHandler>();
        services.AddScoped<ICreateOccupationalSessionHandler, CreateOccupationalSessionHandler>();
        services.AddScoped<ICreateSpeechSessionHandler, CreateSpeechSessionHandler>();
        services.AddScoped<ICreatePsychologySessionHandler, CreatePsychologySessionHandler>();
        services.AddScoped<IGetSessionAndMetricsToChartHandler, GetSessionAndMetricsToChartHandler>();
        services.AddScoped<IGetAttachedFilesBySessionIdHandler, GetAttachedFilesBySessionIdHandler>();
        services.AddScoped<INextAppointmentMessagesHandler, NextAppointmentMessagesHandler>();
        services.AddScoped<ICheckPatientEvolutionHandler, CheckPatientEvolutionHandler>();
        services.AddScoped<IMotivationalMessagesHandler, MotivationalMessagesHandler>();
        services.AddScoped<ISessionCreationService, SessionCreationService>();

        services.AddSingleton<CheckPatientWorseningQueue>();

        return services;
    }
}
