using Application.Interfaces.Handlers._AuditLogs;
using Application.Interfaces.Handlers._IExercises;
using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._AuditLogs.Handlers;
using Application.UseCases._Exercises.Handlers;
using Application.UseCases._MedicalHistories.Handlers;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using QuestPDF.Infrastructure;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Application.Interfaces.Services;
using Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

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

// -------- Swagger Configuration --------

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MS Medical History",
        Version = "v1",
        Description = "API del microservicio de historial."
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

builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IExerciseRepository, ExerciseRepository>();
builder.Services.AddScoped<IMedicalHistoryRepository, MedicalHistoryRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<ICreateAuditLogCommandHandler, CreateAuditLogCommandHandler>();
builder.Services.AddScoped<IBulkCreateAuditLogsCommandHandler, BulkCreateAuditLogsCommandHandler>();
builder.Services.AddScoped<IGetAuditLogByIdQueryHandler, GetAuditLogByIdQueryHandler>();
builder.Services.AddScoped<IGetAuditLogByPatientIdQueryHandler, GetAuditLogByPatientIdQueryHandler>();
builder.Services.AddScoped<IGetAllAuditLogQueryHandler, GetAllAuditLogQueryHandler>();
builder.Services.AddScoped<IGetPagedAuditLogsQueryHandler, GetPagedAuditLogsQueryHandler>();
builder.Services.AddScoped<IGetMonthlyPatientAffiliationsCountQueryHandler, GetMonthlyPatientAffiliationsCountQueryHandler>();

builder.Services.AddScoped<ICreateExerciseCommandHandler, CreateExerciseCommandHandler>();
builder.Services.AddScoped<IGetExerciseByIdQueryHandler, GetExerciseByIdQueryHandler>();
builder.Services.AddScoped<IGetAllExerciseQueryHandler, GetAllExerciseQueryHandler>();
builder.Services.AddScoped<IUpdateExerciseCommandHandler, UpdateExerciseCommandHandler>();
builder.Services.AddScoped<IDeleteExerciseCommandHandler, DeleteExerciseCommandHandler>();

builder.Services.AddScoped<ICreateMedicalHistoryCommandHandler, CreateMedicalHistoryCommandHandler>();
builder.Services.AddScoped<IGetMedicalHistoryByIdQueryHandler, GetMedicalHistoryByIdQueryHandler>();
builder.Services.AddScoped<IGetMedicalHistoryByPatientIdQueryHandler, GetMedicalHistoryByPatientIdQueryHandler>();
builder.Services.AddScoped<IGetPendingExerciseByPatientIdQueryHandler, GetPendingExerciseByPatientIdQueryHandler>();
builder.Services.AddScoped<IGetCompletedExercisesByPatientIdQueryHandler, GetCompletedExercisesByPatientIdQueryHandler>();
builder.Services.AddScoped<IGetAbandonmentCountByMonthQueryHandler, GetAbandonmentCountByMonthQueryHandler>();
builder.Services.AddScoped<IGetAllMedicalHistoryQueryHandler, GetAllMedicalHistoryQueryHandler>();
builder.Services.AddScoped<IUpdateMedicalHistoryCommandHandler, UpdateMedicalHistoryCommandHandler>();
builder.Services.AddScoped<IDeleteMedicalHistoryCommandHandler, DeleteMedicalHistoryCommandHandler>();
builder.Services.AddScoped<ICompleteMedicalHistoryExerciseCommandHandler, CompleteMedicalHistoryExerciseCommandHandler>();
builder.Services.AddScoped<IPdfReportService, PdfReportService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<IPatientService, PatientService>();
// -------- JWT --------

var secretKey = builder.Configuration["JwtSettings:SecretKey"]
    ?? throw new InvalidOperationException("JwtSettings:SecretKey no está configurado.");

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

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHostedService<Api.HostedServices.AssignExerciseBackgroundJob>();

var app = builder.Build();

app.UseMiddleware<Api.Middlewares.ExceptionMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        context.Database.Migrate();

        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error inicializando la base de datos.");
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
