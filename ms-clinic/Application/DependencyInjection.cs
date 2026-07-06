using Application.Interfaces;
using Application.UseCases.Clinics.Handlers;
using Application.UseCases.ClinicsMedicines;
using Application.UseCases.ClinicsMedicines.Handlers;
using Application.UseCases.Medicines.Handlers;
using Application.UseCases.Payments.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateClinicHandler, CreateClinicHandler>();
        services.AddScoped<IGetAllClinicsHandler, GetAllClinicsHandler>();
        services.AddScoped<IGetClinicByIdHandler, GetClinicByIdHandler>();
        services.AddScoped<IGetMedicineStockHandler, GetMedicineStockHandler>();
        services.AddScoped<ICreateClinicMedicineHandler, CreateClinicMedicineHandler>();
        services.AddScoped<IDeleteExpiredMedicinesHandler, DeleteExpiredMedicinesHandler>();
        services.AddScoped<IDeleteClinicMedicineHandler, DeleteClinicMedicineHandler>();
        services.AddScoped<ICreateMedicineHandler, CreateMedicineHandler>();
        services.AddScoped<IGetMedicineByIdHandler, GetMedicineByIdHandler>();
        services.AddScoped<IGetAllMedicinesHandler, GetAllMedicinesHandler>();
        services.AddScoped<ISearchMedicinesFuzzyHandler, SearchMedicinesFuzzyHandler>();
        services.AddScoped<ICreatePaymentHandler, CreatePaymentHandler>();
        services.AddScoped<IGetMonthlyIncomeHandler, GetMonthlyIncomeHandler>();
        services.AddScoped<IExpiredMedicineNotificationHandler, ExpiredMedicineNotificationHandler>();

        return services;
    }
}
