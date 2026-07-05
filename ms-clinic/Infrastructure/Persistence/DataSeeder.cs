using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Sembramos Clínica si está vacía
            if (!await context.Clinics.AnyAsync())
            {
                context.Clinics.Add(new Clinic { Name = "Clinica A", Venue = "Av. Principal 100", PhoneNumber = "12345678", AdminId = 1 });
                await context.SaveChangesAsync();
            }

            // Sembramos Medicina si hay pocos registros
            if (await context.Medicines.CountAsync() < 100)
            {
                context.ClinicMedicines.RemoveRange(context.ClinicMedicines);
                context.Medicines.RemoveRange(context.Medicines);
                await context.SaveChangesAsync();

                context.Medicines.AddRange(new List<Medicine>
                {
                    new Medicine { Name = "Paracetamol", Description = "Analgésico y antipirético" },
                    new Medicine { Name = "Ibuprofeno", Description = "Antiinflamatorio y analgésico" },
                    new Medicine { Name = "Diclofenaco", Description = "Antiinflamatorio no esteroideo" },
                    new Medicine { Name = "Naproxeno", Description = "Antiinflamatorio y analgésico" },
                    new Medicine { Name = "Ketorolaco", Description = "Analgésico de acción rápida" },
                    new Medicine { Name = "Celecoxib", Description = "Antiinflamatorio selectivo" },
                    new Medicine { Name = "Meloxicam", Description = "Antiinflamatorio para problemas articulares" },
                    new Medicine { Name = "Aspirina", Description = "Analgésico y antiagregante plaquetario" },
                    new Medicine { Name = "Amoxicilina", Description = "Antibiótico de amplio espectro" },
                    new Medicine { Name = "Azitromicina", Description = "Antibiótico macrólido" },
                    new Medicine { Name = "Ciprofloxacino", Description = "Antibiótico fluoroquinolona" },
                    new Medicine { Name = "Cefalexina", Description = "Antibiótico cefalosporina" },
                    new Medicine { Name = "Levofloxacino", Description = "Antibiótico para vías respiratorias" },
                    new Medicine { Name = "Doxiciclina", Description = "Antibiótico tetraciclina" },
                    new Medicine { Name = "Omeprazol", Description = "Inhibidor de la bomba de protones" },
                    new Medicine { Name = "Pantoprazol", Description = "Protector gástrico" },
                    new Medicine { Name = "Esomeprazol", Description = "Tratamiento de reflujo gástrico" },
                    new Medicine { Name = "Ranitidina", Description = "Antagonista H2 para úlceras" },
                    new Medicine { Name = "Loratadina", Description = "Antihistamínico de segunda generación" },
                    new Medicine { Name = "Cetirizina", Description = "Antihistamínico para alergias" },
                    new Medicine { Name = "Desloratadina", Description = "Antialérgico sin efecto sedante" },
                    new Medicine { Name = "Clorfenamina", Description = "Antihistamínico clásico" },
                    new Medicine { Name = "Metformina", Description = "Tratamiento de primera línea para diabetes tipo 2" },
                    new Medicine { Name = "Glibenclamida", Description = "Estimulante de secreción de insulina" },
                    new Medicine { Name = "Sitagliptina", Description = "Inhibidor DPP-4 para diabetes" },
                    new Medicine { Name = "Empagliflozina", Description = "Tratamiento para diabetes e insuficiencia cardíaca" },
                    new Medicine { Name = "Losartán", Description = "Antihipertensivo antagonista de receptores de angiotensina" },
                    new Medicine { Name = "Enalapril", Description = "Antihipertensivo inhibidor de la ECA" },
                    new Medicine { Name = "Amlodipino", Description = "Bloqueador de canales de calcio" },
                    new Medicine { Name = "Valsartán", Description = "Tratamiento para hipertensión e insuficiencia cardíaca" },
                    new Medicine { Name = "Bisoprolol", Description = "Betabloqueante cardiólogo" },
                    new Medicine { Name = "Atorvastatina", Description = "Reductor de colesterol (estatina)" },
                    new Medicine { Name = "Rosuvastatina", Description = "Estatina de alta intensidad" },
                    new Medicine { Name = "Clonazepam", Description = "Ansiolítico y anticonvulsivante" },
                    new Medicine { Name = "Alprazolam", Description = "Tratamiento para ansiedad y pánico" },
                    new Medicine { Name = "Sertralina", Description = "Antidepresivo ISRS" },
                    new Medicine { Name = "Escitalopram", Description = "Antidepresivo y ansiolítico" },
                    new Medicine { Name = "Levotiroxina", Description = "Hormona tiroidea sintética" },
                    new Medicine { Name = "Salbutamol", Description = "Broncodilatador de rescate" },
                    new Medicine { Name = "Budesonida", Description = "Corticosteroide inhalado" },
                    new Medicine { Name = "Vitamina C", Description = "Suplemento antioxidante" },
                    new Medicine { Name = "Vitamina D3", Description = "Suplemento para salud ósea" },
                    new Medicine { Name = "Complejo B", Description = "Suplemento vitamínico neuromuscular" },
                    new Medicine { Name = "Ácido Fólico", Description = "Suplemento esencial en el embarazo" },
                    new Medicine { Name = "Sulfato Ferroso", Description = "Suplemento de hierro para anemia" },
                    new Medicine { Name = "Citrato de Magnesio", Description = "Suplemento mineral" },
                    new Medicine { Name = "Ciclobenzaprina", Description = "Relajante muscular esquelético" },
                    new Medicine { Name = "Pridinol", Description = "Miorrelajante de acción central" },
                    new Medicine { Name = "Ketoconazol", Description = "Antimicótico de uso tópico" },
                    new Medicine { Name = "Clotrimazol", Description = "Crema antimicótica" },
                    new Medicine { Name = "Betametasona", Description = "Corticosteroide antiinflamatorio tópico" },
                    new Medicine { Name = "Mupirocina", Description = "Antibiótico tópico para infecciones en piel" },
                    new Medicine { Name = "Ácido Fusídico", Description = "Antibiótico para piel" },
                    new Medicine { Name = "Levonorgestrel", Description = "Anticonceptivo de emergencia" },
                    new Medicine { Name = "Drospirenona", Description = "Anticonceptivo oral" },
                    new Medicine { Name = "Sildenafil", Description = "Tratamiento para disfunción eréctil" },
                    new Medicine { Name = "Tadalafilo", Description = "Tratamiento para disfunción eréctil prolongado" },
                    new Medicine { Name = "Hioscina (Butilescopolamina)", Description = "Antiespasmódico (ej. Buscapina)" },
                    new Medicine { Name = "Propinox", Description = "Antiespasmódico (ej. Sertal)" },
                    new Medicine { Name = "Metoclopramida", Description = "Antiemético y procinético (ej. Reliverán)" },
                    new Medicine { Name = "Domperidona", Description = "Antiemético para náuseas y vómitos" },
                    new Medicine { Name = "Loperamida", Description = "Antidiarreico" },
                    new Medicine { Name = "Dimenhidrinato", Description = "Prevención de mareos y vómitos (ej. Dramamine)" },
                    new Medicine { Name = "Dipirona (Metamizol)", Description = "Analgésico y antipirético fuerte (ej. Novalgina)" },
                    new Medicine { Name = "Ambroxol", Description = "Expectorante y mucolítico" },
                    new Medicine { Name = "Bromhexina", Description = "Mucolítico para tos con flema" },
                    new Medicine { Name = "Dextrometorfano", Description = "Antitusivo para tos seca" },
                    new Medicine { Name = "Ivermectina", Description = "Antiparasitario de amplio espectro" },
                    new Medicine { Name = "Diosmina + Hesperidina", Description = "Flebónico para circulación y varices" }
                });
                await context.SaveChangesAsync();
            }

            // Sembramos Inventario (ClinicMedicine) si está vacío
            if (!await context.ClinicMedicines.AnyAsync())
            {
                // Obtenemos las entidades que acabamos de crear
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
    }
}