using Application.Interfaces;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IServices;
using Application.Interfaces.Services;
using Application.Services;
using Application.UseCases.Disciplines.Handlers;
using Application.UseCases.Patients.Handlers;
using Application.UseCases.Professionals.Handlers;
using Application.UseCases.Specialities.Handlers;
using Application.UseCases.Users.Handlers;
using Domain.Entities;
using Infrastructure.Authentication;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Seeds;
using Infrastructure.Repositories;
using Infrastructure.Repositories.Command;
using Infrastructure.Repositories.Query;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MS_User.Middleware;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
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
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MS User",
        Version = "v1",
        Description = "API del microservicio de usuarios."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Ingresar: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"));
});


builder.Services.AddScoped<UserCreationService>();
builder.Services.AddScoped<ICreateAdminCommandHandler, CreateAdminCommandHandler>();
builder.Services.AddScoped<ICreateSecretaryCommandHandler, CreateSecretaryCommandHandler>();
builder.Services.AddScoped<ICreateProfessionalCommandHandler, CreateProfessionalCommandHandler>();
builder.Services.AddScoped<IGetUserByIdQueryHandler, GetUserByIdQueryHandler>();
builder.Services.AddScoped<IDeleteUserCommandHandler, DeleteUserCommandHandler>();
builder.Services.AddScoped<IGetUsersQueryHandler, GetUsersQueryHandler>();
builder.Services.AddScoped<IRegisterPatientCommandHandler, RegisterPatientCommandHandler>();
builder.Services.AddScoped<IGetPatientByIdQueryHandler, GetPatientByIdQueryHandler>();
builder.Services.AddScoped<IGetPatientPointsByUserIdQueryHandler, GetPatientPointsByUserIdQueryHandler>();
builder.Services.AddScoped<IGetPatientsByIdQueryHandler, GetPatientsByIdQueryHandler>();
builder.Services.AddScoped<ICreatePatientCommandHandler, CreatePatientCommandHandler>();
builder.Services.AddScoped<IDeletePatientCommandHandler, DeletePatientCommandHandler>();
builder.Services.AddScoped<IUpdatePatientHandler, UpdatePatientHandler>();
builder.Services.AddScoped<IUpdatePatientPointsByUserIdCommandHandler, UpdatePatientPointsByUserIdCommandHandler>();
builder.Services.AddScoped<IUpdateUserByAdminHandler, UpdateUserByAdminHandler>();
builder.Services.AddScoped<IUpdateCurrentUserHandler, UpdateCurrentUserHandler>();
builder.Services.AddScoped<ILoginCommandHandler, LoginCommandHandler>();
builder.Services.AddScoped<ICreateDisciplineCommandHandler, CreateDisciplineCommandHandler>();
builder.Services.AddScoped<IGetDisciplineByIdQueryHandler, GetDisciplineByIdQueryHandler>();
builder.Services.AddScoped<IDeleteDisciplineCommandHandler, DeleteDisciplineCommandHandler>();
builder.Services.AddScoped<IUpdateDisciplineCommandHandler, UpdateDisciplineCommandHandler>();
builder.Services.AddScoped<IGetDisciplinesQueryHandler, GetDisciplinesQueryHandler>();
builder.Services.AddScoped<ICreateSpecialityCommandHandler, CreateSpecialityCommandHandler>();
builder.Services.AddScoped<IGetSpecialityByIdQueryHandler, GetSpecialityByIdQueryHandler>();
builder.Services.AddScoped<IUpdateSpecialityPriceByIdCommandHandler, UpdateSpecialityPriceByIdCommandHandler>();
builder.Services.AddScoped<IDeleteSpecialityCommandHandler, DeleteSpecialityCommandHandler>();
builder.Services.AddScoped<IUpdateSpecialityCommandHandler, UpdateSpecialityCommandHandler>();
builder.Services.AddScoped<IGetSpecialitiesQueryHandler, GetSpecialitiesQueryHandler>();
builder.Services.AddScoped<IGetProfessionalIdsByDisciplineQueryHandler, GetProfessionalIdsByDisciplineQueryHandler>();
builder.Services.AddScoped<IGetProfessionalByIdQueryHandler, GetProfessionalByIdQueryHandler>();
builder.Services.AddScoped<IGetProfessionalSpecialityPriceByIdQueryHandler, GetProfessionalSpecialityPriceByIdQueryHandler>();
builder.Services.AddScoped<IUpdatePasswordCommandHandler, UpdatePasswordCommandHandler>();
builder.Services.AddScoped<IGetPatientsDetailsByIdsQueryHandler, GetPatientsDetailsByIdsQueryHandler>();
builder.Services.AddScoped<IGetProfessionalsDetailsByIdsQueryHandler, GetProfessionalsDetailsByIdsQueryHandler>();
builder.Services.AddScoped<IGetSecretariesQueryHandler, GetSecretariesQueryHandler>();
builder.Services.AddScoped<IUpdatePatientsPointsByUserIdsCommandHandler, UpdatePatientsPointsByUserIdsCommandHandler>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IRepositoryProfessionalCommand, RepositoryProfessionalCommand>();
builder.Services.AddScoped<IRepositoryProfessionalQuery, RepositoryProfessionalQuery>();
builder.Services.AddScoped<IRepositoryPatientCommand, RepositoryPatientCommand>();
builder.Services.AddScoped<IRepositoryPatientQuery, RepositoryPatientQuery>();
builder.Services.AddScoped<IRepositoryDisciplineCommand, RepositoryDisciplineCommand>();
builder.Services.AddScoped<IRepositorySpecialityCommand, RepositorySpecialityCommand>();
builder.Services.AddScoped<IRepositoryDisciplineQuery, RepositoryDisciplineQuery>();
builder.Services.AddScoped<IRepositorySpecialityQuery, RepositorySpecialityQuery>();
builder.Services.AddScoped<IRepositoryUserQuery, RepositoryUserQuery>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<IProfessionalAgendaService, ProfessionalAgendaService>();
builder.Services.AddHttpClient<IProfessionalAppointmentService, ProfessionalAppointmentService>();
builder.Services.AddHttpClient<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IJwtProvider, JwtProvider>();


builder.Services.AddDataProtection();
builder.Services
    .AddIdentityCore<User>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 4;
    })
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                var response = JsonSerializer.Serialize(new { message = "No estas autenticado." });
                return context.Response.WriteAsync(response);
            },
            OnForbidden = context =>
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status403Forbidden;

                var response = JsonSerializer.Serialize(new { message = "No tenes permisos para acceder a este recurso." });
                return context.Response.WriteAsync(response);
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

await app.InitializeDatabaseAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
