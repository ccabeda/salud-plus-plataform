using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedClinicAsync(context);
        await SeedMedicinesAsync(context);
        await SeedInventoryAsync(context);
    }

    private static async Task SeedClinicAsync(AppDbContext context)
    {
        if (!await context.Clinics.AnyAsync())
        {
            context.Clinics.Add(new Clinic
            {
                Name = "Clinica A",
                Venue = "Av. Principal 100",
                PhoneNumber = "12345678"
            });

            await context.SaveChangesAsync();
        }

        if (!await context.ClinicAdmins.AnyAsync())
        {
            var clinic = await context.Clinics.FirstAsync();
            context.ClinicAdmins.Add(new ClinicAdmin { ClinicId = clinic.Id, AdminId = 1 });
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedMedicinesAsync(AppDbContext context)
    {
        if (await context.Medicines.CountAsync() >= 100)
        {
            return;
        }

        context.ClinicMedicines.RemoveRange(context.ClinicMedicines);
        context.Medicines.RemoveRange(context.Medicines);
        await context.SaveChangesAsync();

        context.Medicines.AddRange(MedicineSeedData.GetMedicines());
        await context.SaveChangesAsync();
    }

    private static async Task SeedInventoryAsync(AppDbContext context)
    {
        if (await context.ClinicMedicines.AnyAsync())
        {
            return;
        }

        var clinic = await context.Clinics.FirstAsync();
        var medicine = await context.Medicines.FirstAsync();

        context.ClinicMedicines.Add(new ClinicMedicine
        {
            ClinicId = clinic.Id,
            MedicineId = medicine.Id,
            Price = 5000,
            Stock = 150,
            MinStock = 20
        });

        await context.SaveChangesAsync();
    }
}
