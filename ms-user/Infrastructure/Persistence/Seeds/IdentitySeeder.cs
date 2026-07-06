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
    private const int DefaultSeedClinicId = 1;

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
        foreach (var disciplineSeed in IdentitySeedData.CoreDisciplines)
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
            .Where(discipline => IdentitySeedData.CoreDisciplines.Select(seed => seed.Id).Contains(discipline.Id))
            .Select(discipline => discipline.Id)
            .ToListAsync();

        var missingDisciplines = IdentitySeedData.CoreDisciplines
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
        foreach (var specialitySeed in IdentitySeedData.CoreSpecialities)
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

        var coreSpecialityIds = IdentitySeedData.CoreSpecialities.Select(seed => seed.Id).ToList();
        var existingIds = await dbContext.Specialities
            .Where(speciality => coreSpecialityIds.Contains(speciality.Id))
            .Select(speciality => speciality.Id)
            .ToListAsync();

        var missingSpecialities = IdentitySeedData.CoreSpecialities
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
        var seedPassword = GetSeedDefaultPassword(services);

        foreach (var professionalSeed in IdentitySeedData.CoreProfessionals)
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
                    ClinicId = DefaultSeedClinicId
                };

                var createResult = await userManager.CreateAsync(user, seedPassword);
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

            await EnsureCoreProfessionalAsync(dbContext, user.Id, professionalSeed);
        }
    }

    private static async Task<Professional> EnsureCoreProfessionalAsync(
        ApplicationDbContext dbContext,
        int userId,
        (int Id, string Email, string Name, string Surname, string Phone, int SpecialityId, string Licence) professionalSeed)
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
            existingUser.Name = name;
            existingUser.Surname = surname;
            existingUser.PhoneNumber = phoneNumber;
            existingUser.ClinicId = clinicId;

            var updateResult = await userManager.UpdateAsync(existingUser);
            if (!updateResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", updateResult.Errors.Select(error => error.Description)));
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

    private static string GetSeedDefaultPassword(IServiceProvider services)
    {
        var configuration = services.GetRequiredService<IConfiguration>();
        var password = configuration["SeedUsers:DefaultPassword"];

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("La contraseña default de usuarios seed no está configurada.");
        }

        return password;
    }

    private static async Task SeedCorePatientsAsync(IServiceProvider services)
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        var seedPassword = GetSeedDefaultPassword(services);

        foreach (var patientSeed in IdentitySeedData.CorePatients)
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

                var createResult = await userManager.CreateAsync(user, seedPassword);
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
        var seedPassword = GetSeedDefaultPassword(services);

        var existingUser = await userManager.FindByEmailAsync(IdentitySeedData.CoreSecretary.Email);
        if (existingUser is null)
        {
            existingUser = new User
            {
                Email = IdentitySeedData.CoreSecretary.Email,
                UserName = IdentitySeedData.CoreSecretary.Email,
                Name = IdentitySeedData.CoreSecretary.Name,
                Surname = IdentitySeedData.CoreSecretary.Surname,
                PhoneNumber = IdentitySeedData.CoreSecretary.Phone,
                ClinicId = DefaultSeedClinicId
            };

            var createResult = await userManager.CreateAsync(existingUser, seedPassword);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", createResult.Errors.Select(error => error.Description)));
            }
        }
        else
        {
            existingUser.Name = IdentitySeedData.CoreSecretary.Name;
            existingUser.Surname = IdentitySeedData.CoreSecretary.Surname;
            existingUser.PhoneNumber = IdentitySeedData.CoreSecretary.Phone;
            existingUser.ClinicId = DefaultSeedClinicId;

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
        var seedPassword = GetSeedDefaultPassword(services);

        foreach (var workerSeed in IdentitySeedData.CoreClinicWorkers)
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

                var createResult = await userManager.CreateAsync(existingUser, seedPassword);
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
        var seedPassword = GetSeedDefaultPassword(services);

        var existingUser = await userManager.FindByEmailAsync(IdentitySeedData.ClinicServiceUser.Email);
        if (existingUser is null)
        {
            existingUser = new User
            {
                Email = IdentitySeedData.ClinicServiceUser.Email,
                UserName = IdentitySeedData.ClinicServiceUser.Email,
                Name = IdentitySeedData.ClinicServiceUser.Name,
                Surname = IdentitySeedData.ClinicServiceUser.Surname,
                PhoneNumber = IdentitySeedData.ClinicServiceUser.Phone,
                ClinicId = DefaultSeedClinicId
            };

            var createResult = await userManager.CreateAsync(existingUser, seedPassword);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", createResult.Errors.Select(error => error.Description)));
            }
        }
        else
        {
            existingUser.Name = IdentitySeedData.ClinicServiceUser.Name;
            existingUser.Surname = IdentitySeedData.ClinicServiceUser.Surname;
            existingUser.PhoneNumber = IdentitySeedData.ClinicServiceUser.Phone;
            existingUser.ClinicId = DefaultSeedClinicId;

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
