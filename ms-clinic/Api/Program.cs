using System.Text;
using Application.Interfaces;
using Application.UseCases.Clinics.Handlers;
using Application.UseCases.ClinicsMedicines;
using Application.UseCases.ClinicsMedicines.Handlers;
using Application.UseCases.Medicines.Handlers;
using Application.UseCases.Payments.Handlers;
using Infrastructure;
using Infrastructure.BackgroundJobs;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Services.Email;
using Infrastructure.Services.Excel;
using Infrastructure.Services.Microservices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!))
    };
});

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




// AC� Centralizamos todo lo de la base de datos 
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IClinicRepository, ClinicRepository>();

// Registramos el Handler (Interfaz + Clase Concreta)
builder.Services.AddScoped<ICreateClinicHandler, CreateClinicHandler>();

builder.Services.AddScoped<IGetAllClinicsHandler, GetAllClinicsHandler>();

builder.Services.AddScoped<IGetClinicByIdHandler, GetClinicByIdHandler>();

builder.Services.AddScoped<IClinicMedicineRepository, ClinicMedicineRepository>();
builder.Services.AddScoped<IGetMedicineStockHandler, GetMedicineStockHandler>();

builder.Services.AddScoped<ICreateClinicMedicineHandler, CreateClinicMedicineHandler>();

builder.Services.AddScoped<ICreateMedicineHandler, CreateMedicineHandler>();
builder.Services.AddScoped<IGetMedicineByIdHandler, GetMedicineByIdHandler>();
builder.Services.AddScoped<IGetAllMedicinesHandler, GetAllMedicinesHandler>();
builder.Services.AddScoped<ISearchMedicinesFuzzyHandler, SearchMedicinesFuzzyHandler>();

builder.Services.AddScoped<IMedicineRepository, MedicineRepository>();
builder.Services.AddScoped<IDeleteExpiredMedicinesHandler, DeleteExpiredMedicinesHandler>();

builder.Services.AddScoped<IDeleteClinicMedicineHandler, DeleteClinicMedicineHandler>();

builder.Services.AddHttpClient();

builder.Services.AddScoped<IMicroserviceUser, MicroserviceUser>();
builder.Services.AddScoped<IExpiredMedicineNotificationHandler, ExpiredMedicineNotificationHandler>();

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddHostedService<ExpiredMedicineBackground>();

builder.Services.AddScoped<IExcelReportService, ExcelReportService>();

builder.Services.Configure<EmailSettings>( builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<ICreatePaymentHandler, CreatePaymentHandler>();
builder.Services.AddScoped<IGetMonthlyIncomeHandler, GetMonthlyIncomeHandler>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddHttpClient<IMicroserviceHistory, MicroserviceHistory>();
builder.Services.AddHttpClient<IMicroserviceAppointment, MicroserviceAppointment>();

var app = builder.Build();

// 1. Creamos un scope para acceder a los servicios
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        // 1. Aplicamos migraciones autom�ticamente
        await context.Database.MigrateAsync();

        // 2. Ejecutamos el Seeder
        await DataSeeder.SeedAsync(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurri� un error al migrar o sembrar la base de datos.");
    }
}



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
