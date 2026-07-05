using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Application.UseCases._Agenda.Handlers;
using Application.UseCases._Appointment.Handlers;
using Application.UseCases._Session.Handlers;
using Infrastructure.BackgroundJobs;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Repositories.Commands;
using Infrastructure.Repositories.Queries;
using Infrastructure.Services;
using Infrastructure.Services.Email;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Presentation.Middlewares;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errores = context.ModelState
                .Where(e => e.Value.Errors.Count > 0)
                .Select(e => new
                {
                    Campo = e.Key,
                    Mensaje = e.Value.Errors.Any(err => err.Exception is System.Text.Json.JsonException)
                        ? "El valor enviado no coincide con las opciones permitidas para este campo."
                        : e.Value.Errors.First().ErrorMessage
                }).ToList();
            return new BadRequestObjectResult(new
            {
                Status = 400,
                Title = "Error de validacion en los datos enviados",
                Errors = errores
            });
        };
    });


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// -------- Swagger Authorize --------

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MS Appointment",
        Version = "v1",
        Description = "API del microservicio de turnos."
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

// -------- Database Connection --------

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));

// Enable CORS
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

// -------- Dependency Injection --------
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Agenda
builder.Services.AddScoped<ICreateProfessionalAgendaHandler, CreateProfessionalAgendaHandler>();
builder.Services.AddScoped<IRepositoryAgendaCommand, RepositoryAgendaCommand>();
builder.Services.AddScoped<IGetAgendaTotalHandler, GetAgendaTotalHandler>();
builder.Services.AddScoped<IRepositoryAgendaQuery, RepositoryAgendaQuery>();
builder.Services.AddScoped<IGetAgendaByProfessionalIdHandler, GetAgendaByProfessionalIdHandler>();

// Metrics
builder.Services.AddScoped<IRepositorySessionCommand, RepositorySessionCommand>();
builder.Services.AddScoped<IRepositoryMetricCommand, RepositoryMetricCommand>();
builder.Services.AddScoped<IRepositorySessionQuery, RepositorySessionQuery>();
builder.Services.AddScoped<IRepositoryMetricsQuery, RepositoryMetricsQuery>();
builder.Services.AddScoped<IRepositoryAttachedFilesCommand, RepositoryAttachedFilesCommand>();
builder.Services.AddScoped<IRepositoryAttachedFileQuery, RepositoryAttachedFileQuery>();

builder.Services.AddScoped<ICreateKinesiologySessionHandler, CreateKinesiologySessionHandler>();
builder.Services.AddScoped<ICreateOccupationalSessionHandler, CreateOccupationalSessionHandler>();
builder.Services.AddScoped<ICreateSpeechSessionHandler, CreateSpeechSessionHandler>();
builder.Services.AddScoped<ICreatePsychologySessionHandler, CreatePsychologySessionHandler>();
builder.Services.AddScoped<IGetSessionAndMetricsToChartHandler, GetSessionAndMetricsToChartHandler>();
builder.Services.AddScoped<IGetAttachedFilesBySessionIdHandler, GetAttachedFilesBySessionIdHandler>();

// Appointment
builder.Services.AddScoped<ICreateAppointmentHandler, CreateAppointmentHandler>();
builder.Services.AddScoped<IRepositoryAppointmentCommand, RepositoryAppointmentCommand>();
builder.Services.AddScoped<IRepositoryAppointmentQuery, RepositoryAppointmentQuery>();
builder.Services.AddScoped<IMarkAppointmentAssistanceHandler, MarkAppointmentAssistanceHandler>();
builder.Services.AddScoped<IGetActiveAppointmentsByPatientHandler, GetActiveAppointmentsByPatientHandler>();
builder.Services.AddScoped<IGetActiveAppointmentsByProfessionalHandler, GetActiveAppointmentsByProfessionalHandler>();
builder.Services.AddScoped<IGetAppointmentsByPatientAndDisciplineHandler, GetAppointmentsByPatientAndDisciplineHandler>();
builder.Services.AddScoped<IGetTodayAppointmentsByProfessionalHandler, GetTodayAppointmentsByProfessionalHandler>();
builder.Services.AddScoped<IGetNextAppointmentByPatientHandler, GetNextAppointmentByPatientHandler>();
builder.Services.AddScoped<IGetNextAppointmentsByListPatientsIdsHandler, GetNextAppointmentsByListPatientsIdsHandler>();
builder.Services.AddScoped<IDeleteAppointmentHandler, DeleteAppointmentHandler>();
builder.Services.AddScoped<IRescheduleAppointmentHandler, RescheduleAppointmentHandler>();
builder.Services.AddScoped<IGetAllActiveAppointmentsByDisciplineHandler, GetAllActiveAppointmentsByDisciplineHandler>();
builder.Services.AddScoped<IGenerateAlertHandler, GenerateAlertHandler>();
builder.Services.AddScoped<ICreateSpecialAppointmentHandler, CreateSpecialAppointmentHandler>();
builder.Services.AddScoped<IGetSpecialAppointmentsByProfessionalHandler, GetSpecialAppointmentsByProfessionalHandler>();
builder.Services.AddScoped<IGetMonthlyProfessionalAppointmentsHandler, GetMonthlyProfessionalAppointmentsHandler>();
builder.Services.AddScoped<IMarkTodayAppointmentsAsAssistedHandler, MarkTodayAppointmentsAsAssistedHandler>();
builder.Services.AddScoped<IGetMonthlyAppointmentAssistanceCountHandler, GetMonthlyAppointmentAssistanceCountHandler>();
builder.Services.AddScoped<IGetAppointmentPaymentHandler, GetAppointmentPaymentHandler>();
builder.Services.AddScoped<IMarkAppointmentPaidHandler, MarkAppointmentPaidHandler>();

// Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<IMicroserviceUser, MicroserviceUser>();
builder.Services.AddHttpClient<IMicroserviceHistory, MicroserviceHistory>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddHttpClient<IWhatsAppService, WhatsAppService>();

builder.Host.ConfigureHostOptions(o =>
{
    o.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
});

// Background Services
builder.Services.AddSingleton<CheckPatientWorseningQueue>();
builder.Services.AddHostedService<CheckWorseningBackgroundService>();
builder.Services.AddHostedService<NotifyNextAppointmentsBackgroundService>();
builder.Services.AddHostedService<MotivationalMessagesBackgroundService>();
builder.Services.AddHostedService<AbsenceAlertBackgroundService>();

// Background Services Handlers
builder.Services.AddScoped<INextAppointmentMessagesHandler, NextAppointmentMessagesHandler>();
builder.Services.AddScoped<ICheckPatientEvolutionHandler, CheckPatientEvolutionHandler>();
builder.Services.AddScoped<IMotivationalMessagesHandler, MotivationalMessagesHandler>();
builder.Services.AddScoped<IGenerateAlertHandler, GenerateAlertHandler>();

// -------- JWT --------
var secretKey = builder.Configuration.GetSection("JwtSettings:SecretKey").Value;
var keyBytes = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(config =>
{
    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})

.AddJwtBearer(config =>
{
    config.RequireHttpsMetadata = false;
    config.SaveToken = true;

    config.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

        ValidateIssuer = false,
        ValidateAudience = false,

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication(); // Who is? analize JWT
app.UseAuthorization();  // Has permission? [Authorize(Roles = "who")]

app.MapControllers();



// -------- Automathic Migration --------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
}

app.Run();
