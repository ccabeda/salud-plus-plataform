using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.DTOs;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.Seeds;

public static class IdentitySeeder
{
    private static readonly (int Id, string Name, string Description)[] CoreDisciplines =
    [
        (1, "Kinesiologia", "Rehabilitacion fisica y seguimiento funcional."),
        (2, "Terapia Ocupacional", "Evaluacion y tratamiento para mejorar la autonomia funcional."),
        (3, "Fonoaudiologia", "Evaluacion y tratamiento de comunicacion, voz y deglucion."),
        (4, "Psicologia", "Acompanamiento psicologico y evaluacion clinica.")
    ];

    private static readonly (int Id, int DisciplineId, string Name, string Description, decimal Price)[] CoreSpecialities =
    [
        (1, 1, "Kinesiologia funcional", "Rehabilitacion y seguimiento funcional.", 30000.00m),
        (2, 2, "Terapia ocupacional clinica", "Intervenciones para autonomia y actividades diarias.", 30000),
        (3, 3, "Fonoaudiologia clinica", "Tratamiento de lenguaje, voz y deglucion.", 40000),
        (4, 4, "Psicologia clinica", "Evaluacion y acompanamiento psicologico.", 35000),

        (5, 1, "Kinesiología Neurológica", "Rehabilitación en pacientes con accidentes cerebrovasculares (ACV), lesiones medulares, Parkinson u otras afecciones del sistema nervioso.", 40000),
        (6, 2, "Rehabilitación Integral", "Enfocada en la recuperación funcional de personas con secuelas neurológicas (ACV, traumatismos, lesiones medulares), musculoesqueléticas o amputaciones.", 35000),
        (7, 3, "Rehabilitación Auditiva", "Adaptación de audífonos, implantes cocleares y entrenamiento auditivo para personas con hipoacusia.", 40000),
        (8, 4, "Rehabilitación Cognitiva", "Terapias enfocadas en la recuperación o compensación del lenguaje y las habilidades de pensamiento.", 45000)
    ];

    private static readonly (int Id, string Email, string Password, string Name, string Surname, string Phone, int SpecialityId, string Licence)[] CoreProfessionals =
    [
        (1, "kinesiologo@salud.com", "1234", "Laura", "Kinesiologa", "3511000001", 1, "KIN-1001"),
        (2, "terapeuta.ocupacional@salud.com", "1234", "Martin", "Terapeuta", "3511000002", 2, "TO-1002"),
        (3, "fonoaudiologa@salud.com", "1234", "Sofia", "Fonoaudiologa", "3511000003", 3, "FON-1003"),
        (4, "psicologa@salud.com", "1234", "Valentina", "Psicologa", "3511000004", 4, "PSI-1004"),

        (5, "kinesiologo2@salud.com", "1234", "Luisa", "Kinesiologa", "3511000001", 1, "KIN-1002"),
        (6, "terapeuta.ocupacional2@salud.com", "1234", "Martina", "Terapeuta", "3511000002", 2, "TO-1003"),
        (7, "fonoaudiologa2@salud.com", "1234", "Josefina", "Fonoaudiologa", "3511000003", 3, "FON-1004"),
        (8, "psicologa2@salud.com", "1234", "Valentin", "Psicologa", "3511000004", 4, "PSI-1005"),

        (9, "kinesiologo3@salud.com", "1234", "Luisana", "Kinesiologa", "3511000001", 5, "KIN-1004"),
        (10, "terapeuta.ocupacional3@salud.com", "1234", "Marta", "Terapeuta", "3511000002", 6, "TO-1005"),
        (11, "fonoaudiologa3@salud.com", "1234", "Jose", "Fonoaudiologa", "3511000003", 7, "FON-1006"),
        (12, "psicologa3@salud.com", "1234", "Valeria", "Psicologa", "3511000004", 8, "PSI-1007")
    ];

    private static readonly (string Email, string Password, string Name, string Surname, string Phone) CoreSecretary =
        ("secretaria@salud.com", "1234", "Secretaria", "Local", "3511000099");

    private static readonly (string Email, string Password, string Name, string Surname, string Phone) ClinicServiceUser =
        ("clinic_service@salud.com", "1234", "Clinic", "Service", "0000000000");

    private static readonly (string Email, string Password, string Name, string Surname, string Phone, int ClinicId)[] CoreClinicWorkers =
    [
        ("appointment_c1@salud.com", "1234", "Appointment Worker", "Clinica 1", "0000000001", 1),
        ("history_c1@salud.com", "1234", "History Worker", "Clinica 1", "0000000002", 1),
        ("appointment_c2@salud.com", "1234", "Appointment Worker", "Clinica 2", "0000000003", 2),
        ("history_c2@salud.com", "1234", "History Worker", "Clinica 2", "0000000004", 2)
    ];

    private static readonly (string Email, string Password, string Name, string Surname, string Phone, int ClinicId, DateTime BirthDate, string HealthInsurance)[] CorePatients =
    [
        ("paciente.juan@salud.com", "1234", "Juan", "Perez", "3512000001", 1, new DateTime(1988, 4, 12), "OSDE"),
        ("paciente.ana@salud.com", "1234", "Ana", "Gomez", "3512000002", 1, new DateTime(1995, 9, 23), "Swiss Medical"),
        ("paciente.lucia@salud.com", "1234", "Lucia", "Fernandez", "3512000003", 2, new DateTime(1979, 1, 8), "Galeno"),
        ("paciente.mateo@salud.com", "1234", "Mateo", "Rodriguez", "3512000004", 2, new DateTime(2012, 6, 17), "Medife")
    ];

    private static readonly List<CreateProfessionalAgendaRequest> CoreProfessionalAgenda =
    [
        new() { WeekDay = "Monday", StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
        new() { WeekDay = "Tuesday", StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
        new() { WeekDay = "Wednesday", StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
        new() { WeekDay = "Thursday", StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
        new() { WeekDay = "Friday", StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) }
    ];

    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var roles = new[]
        {
            UserRoles.Admin,
            UserRoles.Patient,
            UserRoles.Professional,
            UserRoles.Secretary,
            UserRoles.ClinicService,
            UserRoles.ClinicWorker
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<int>(role));
            }
        }

        await SeedCoreDisciplinesAsync(dbContext);
        await SeedCoreSpecialitiesAsync(dbContext);
        await SeedAdminUserAsync(services);
        await SeedClinicServiceUserAsync(services);
        await SeedCoreSecretaryAsync(services);
        await SeedCoreProfessionalsAsync(services);
        await SeedCorePatientsAsync(services);
        await SeedCoreClinicWorkersAsync(services);
    }

    private static async Task SeedCoreDisciplinesAsync(ApplicationDbContext dbContext)
    {
        foreach (var disciplineSeed in CoreDisciplines)
        {
            var existingDiscipline = await dbContext.Disciplines.FindAsync(disciplineSeed.Id);

            if (existingDiscipline is null)
            {
                continue;
            }

            existingDiscipline.Name = disciplineSeed.Name;
            existingDiscipline.Description = disciplineSeed.Description;
        }

        await dbContext.SaveChangesAsync();

        var existingIds = await dbContext.Disciplines
            .Where(discipline => CoreDisciplines.Select(seed => seed.Id).Contains(discipline.Id))
            .Select(discipline => discipline.Id)
            .ToListAsync();

        var missingDisciplines = CoreDisciplines
            .Where(seed => !existingIds.Contains(seed.Id))
            .ToList();

        if (missingDisciplines.Count == 0)
        {
            return;
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            await dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Disciplines] ON");

            foreach (var disciplineSeed in missingDisciplines)
            {
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                     INSERT INTO [Disciplines] ([Id], [Name], [Description])
                     VALUES ({disciplineSeed.Id}, {disciplineSeed.Name}, {disciplineSeed.Description})
                     """);
            }

            await dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Disciplines] OFF");
            await transaction.CommitAsync();
        }
        catch
        {
            await dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Disciplines] OFF");
            throw;
        }
    }

    private static async Task SeedCoreSpecialitiesAsync(ApplicationDbContext dbContext)
    {
        foreach (var specialitySeed in CoreSpecialities)
        {
            var existingSpeciality = await dbContext.Specialities.FindAsync(specialitySeed.Id);

            if (existingSpeciality is null)
            {
                continue;
            }

            existingSpeciality.DisciplineId = specialitySeed.DisciplineId;
            existingSpeciality.Name = specialitySeed.Name;
            existingSpeciality.Description = specialitySeed.Description;
            existingSpeciality.Price = specialitySeed.Price;
        }

        await dbContext.SaveChangesAsync();

        var coreSpecialityIds = CoreSpecialities.Select(seed => seed.Id).ToList();
        var existingIds = await dbContext.Specialities
            .Where(speciality => coreSpecialityIds.Contains(speciality.Id))
            .Select(speciality => speciality.Id)
            .ToListAsync();

        var missingSpecialities = CoreSpecialities
            .Where(seed => !existingIds.Contains(seed.Id))
            .ToList();

        if (missingSpecialities.Count == 0)
        {
            return;
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            await dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Specialities] ON");

            foreach (var specialitySeed in missingSpecialities)
            {
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                     INSERT INTO [Specialities] ([Id], [DisciplineId], [Name], [Description], [Price])
                     VALUES ({specialitySeed.Id}, {specialitySeed.DisciplineId}, {specialitySeed.Name}, {specialitySeed.Description}, {specialitySeed.Price})
                     """);
            }

            await dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Specialities] OFF");
            await transaction.CommitAsync();
        }
        catch
        {
            await dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Specialities] OFF");
            throw;
        }
    }

    private static async Task SeedCoreProfessionalsAsync(IServiceProvider services)
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var jwtProvider = services.GetRequiredService<IJwtProvider>();
        var httpClientFactory = services.GetRequiredService<IHttpClientFactory>();

        var adminEmail = configuration["AdminSeed:Email"];
        var adminUser = string.IsNullOrWhiteSpace(adminEmail)
            ? null
            : await userManager.FindByEmailAsync(adminEmail);
        var agendaToken = adminUser is null
            ? null
            : jwtProvider.GenerateToken(adminUser, [UserRoles.Admin, UserRoles.Secretary]);

        foreach (var professionalSeed in CoreProfessionals)
        {
            var user = await userManager.FindByEmailAsync(professionalSeed.Email);

            if (user is null)
            {
                user = new User
                {
                    Email = professionalSeed.Email,
                    UserName = professionalSeed.Email,
                    Name = professionalSeed.Name,
                    Surname = professionalSeed.Surname,
                    PhoneNumber = professionalSeed.Phone,
                    ClinicId = 1
                };

                var createResult = await userManager.CreateAsync(user, professionalSeed.Password);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", createResult.Errors.Select(error => error.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, UserRoles.Professional))
            {
                var roleResult = await userManager.AddToRoleAsync(user, UserRoles.Professional);
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", roleResult.Errors.Select(error => error.Description)));
                }
            }

            var professional = await EnsureCoreProfessionalAsync(dbContext, user.Id, professionalSeed);

            if (!string.IsNullOrWhiteSpace(agendaToken))
            {
                await EnsureProfessionalAgendaAsync(httpClientFactory, configuration, agendaToken, professional.Id);
            }
        }
    }

    private static async Task<Professional> EnsureCoreProfessionalAsync(
        ApplicationDbContext dbContext,
        int userId,
        (int Id, string Email, string Password, string Name, string Surname, string Phone, int SpecialityId, string Licence) professionalSeed)
    {
        var currentProfessional = await dbContext.Professionals
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.UserId == userId);

        if (currentProfessional?.Id == professionalSeed.Id)
        {
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"""
                 UPDATE [Professionals]
                 SET [SpecialityId] = {professionalSeed.SpecialityId}, [Licence] = {professionalSeed.Licence}
                 WHERE [Id] = {professionalSeed.Id}
                 """);

            dbContext.ChangeTracker.Clear();
            return await dbContext.Professionals.FirstAsync(item => item.Id == professionalSeed.Id);
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            if (currentProfessional is not null)
            {
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"DELETE FROM [Professionals] WHERE [Id] = {currentProfessional.Id}");
            }

            var desiredProfessionalExists = await dbContext.Professionals
                .AsNoTracking()
                .AnyAsync(item => item.Id == professionalSeed.Id);

            if (desiredProfessionalExists)
            {
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                     UPDATE [Professionals]
                     SET [UserId] = {userId}, [SpecialityId] = {professionalSeed.SpecialityId}, [Licence] = {professionalSeed.Licence}
                     WHERE [Id] = {professionalSeed.Id}
                     """);
            }
            else
            {
                await dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Professionals] ON");
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                     INSERT INTO [Professionals] ([Id], [UserId], [SpecialityId], [Licence])
                     VALUES ({professionalSeed.Id}, {userId}, {professionalSeed.SpecialityId}, {professionalSeed.Licence})
                     """);
                await dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Professionals] OFF");
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await dbContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Professionals] OFF");
            throw;
        }

        dbContext.ChangeTracker.Clear();
        return await dbContext.Professionals.FirstAsync(item => item.Id == professionalSeed.Id);
    }

    private static async Task EnsureProfessionalAgendaAsync(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        string token,
        int professionalId)
    {
        var agendaBaseUrl = configuration["ExternalServices:AgendaBaseUrl"];
        if (string.IsNullOrWhiteSpace(agendaBaseUrl))
        {
            return;
        }

        var baseUrl = agendaBaseUrl.TrimEnd('/');
        var httpClient = httpClientFactory.CreateClient();
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            var currentAgenda = await httpClient.GetFromJsonAsync<List<object>>($"{baseUrl}/api/v1/clinics/1/professionals/{professionalId}/agenda");
            if (currentAgenda is { Count: > 0 })
            {
                return;
            }

            var response = await httpClient.PostAsJsonAsync($"{baseUrl}/api/v1/clinics/1/professionals/{professionalId}/agenda", CoreProfessionalAgenda);
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"No se pudo seedear la agenda del profesional {professionalId}. {message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"No se pudo seedear la agenda del profesional {professionalId}. {ex.Message}");
        }
    }

    private static async Task SeedAdminUserAsync(IServiceProvider services)
    {
        var configuration = services.GetRequiredService<IConfiguration>();
        var userManager = services.GetRequiredService<UserManager<User>>();

        var email = configuration["AdminSeed:Email"];
        var password = configuration["AdminSeed:Password"];
        var name = configuration["AdminSeed:Name"];
        var surname = configuration["AdminSeed:Surname"];
        var phoneNumber = configuration["AdminSeed:PhoneNumber"];
        var clinicIdValue = configuration["AdminSeed:ClinicId"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(surname) ||
            !int.TryParse(clinicIdValue, out var clinicId))
        {
            return;
        }

        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser is null)
        {
            existingUser = new User
            {
                Email = email,
                UserName = email,
                Name = name,
                Surname = surname,
                PhoneNumber = phoneNumber,
                ClinicId = clinicId
            };

            var createResult = await userManager.CreateAsync(existingUser, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", createResult.Errors.Select(error => error.Description)));
            }
        }
        else
        {
            var removePasswordResult = await userManager.RemovePasswordAsync(existingUser);
            if (!removePasswordResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", removePasswordResult.Errors.Select(error => error.Description)));
            }

            var addPasswordResult = await userManager.AddPasswordAsync(existingUser, password);
            if (!addPasswordResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", addPasswordResult.Errors.Select(error => error.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(existingUser, UserRoles.Admin))
        {
            var roleResult = await userManager.AddToRoleAsync(existingUser, UserRoles.Admin);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", roleResult.Errors.Select(error => error.Description)));
            }
        }
    }

    private static async Task SeedCorePatientsAsync(IServiceProvider services)
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<User>>();

        foreach (var patientSeed in CorePatients)
        {
            var user = await userManager.FindByEmailAsync(patientSeed.Email);

            if (user is null)
            {
                user = new User
                {
                    Email = patientSeed.Email,
                    UserName = patientSeed.Email,
                    Name = patientSeed.Name,
                    Surname = patientSeed.Surname,
                    PhoneNumber = patientSeed.Phone,
                    ClinicId = patientSeed.ClinicId
                };

                var createResult = await userManager.CreateAsync(user, patientSeed.Password);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", createResult.Errors.Select(error => error.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, UserRoles.Patient))
            {
                var roleResult = await userManager.AddToRoleAsync(user, UserRoles.Patient);
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", roleResult.Errors.Select(error => error.Description)));
                }
            }

            var patient = await dbContext.Patients.FirstOrDefaultAsync(item => item.UserId == user.Id);
            if (patient is not null)
            {
                continue;
            }

            await dbContext.Patients.AddAsync(new Patient
            {
                UserId = user.Id,
                BirthDate = patientSeed.BirthDate,
                HealthInsurance = patientSeed.HealthInsurance,
                Points = 0,
                Level = "Bronze"
            });

            await dbContext.SaveChangesAsync();
        }
    }

    private static async Task SeedCoreSecretaryAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<User>>();

        var existingUser = await userManager.FindByEmailAsync(CoreSecretary.Email);
        if (existingUser is null)
        {
            existingUser = new User
            {
                Email = CoreSecretary.Email,
                UserName = CoreSecretary.Email,
                Name = CoreSecretary.Name,
                Surname = CoreSecretary.Surname,
                PhoneNumber = CoreSecretary.Phone,
                ClinicId = 1
            };

            var createResult = await userManager.CreateAsync(existingUser, CoreSecretary.Password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", createResult.Errors.Select(error => error.Description)));
            }
        }
        else
        {
            existingUser.Name = CoreSecretary.Name;
            existingUser.Surname = CoreSecretary.Surname;
            existingUser.PhoneNumber = CoreSecretary.Phone;
            existingUser.ClinicId = 1;

            var updateResult = await userManager.UpdateAsync(existingUser);
            if (!updateResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", updateResult.Errors.Select(error => error.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(existingUser, UserRoles.Secretary))
        {
            var roleResult = await userManager.AddToRoleAsync(existingUser, UserRoles.Secretary);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", roleResult.Errors.Select(error => error.Description)));
            }
        }
    }


    private static async Task SeedCoreClinicWorkersAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<User>>();

        foreach (var workerSeed in CoreClinicWorkers)
        {
            var existingUser = await userManager.FindByEmailAsync(workerSeed.Email);
            if (existingUser is null)
            {
                existingUser = new User
                {
                    Email = workerSeed.Email,
                    UserName = workerSeed.Email,
                    Name = workerSeed.Name,
                    Surname = workerSeed.Surname,
                    PhoneNumber = workerSeed.Phone,
                    ClinicId = workerSeed.ClinicId
                };

                var createResult = await userManager.CreateAsync(existingUser, workerSeed.Password);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", createResult.Errors.Select(error => error.Description)));
                }
            }
            else
            {
                existingUser.ClinicId = workerSeed.ClinicId;
                var updateResult = await userManager.UpdateAsync(existingUser);
                if (!updateResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", updateResult.Errors.Select(error => error.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(existingUser, UserRoles.ClinicWorker))
            {
                var roleResult = await userManager.AddToRoleAsync(existingUser, UserRoles.ClinicWorker);
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", roleResult.Errors.Select(error => error.Description)));
                }
            }
        }
    }

    private static async Task SeedClinicServiceUserAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<User>>();

        var existingUser = await userManager.FindByEmailAsync(ClinicServiceUser.Email);
        if (existingUser is null)
        {
            existingUser = new User
            {
                Email = ClinicServiceUser.Email,
                UserName = ClinicServiceUser.Email,
                Name = ClinicServiceUser.Name,
                Surname = ClinicServiceUser.Surname,
                PhoneNumber = ClinicServiceUser.Phone,
                ClinicId = 1
            };

            var createResult = await userManager.CreateAsync(existingUser, ClinicServiceUser.Password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", createResult.Errors.Select(error => error.Description)));
            }
        }
        else
        {
            existingUser.Name = ClinicServiceUser.Name;
            existingUser.Surname = ClinicServiceUser.Surname;
            existingUser.PhoneNumber = ClinicServiceUser.Phone;
            existingUser.ClinicId = 1;

            var updateResult = await userManager.UpdateAsync(existingUser);
            if (!updateResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", updateResult.Errors.Select(error => error.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(existingUser, UserRoles.ClinicService))
        {
            var roleResult = await userManager.AddToRoleAsync(existingUser, UserRoles.ClinicService);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", roleResult.Errors.Select(error => error.Description)));
            }
        }
    }

}
