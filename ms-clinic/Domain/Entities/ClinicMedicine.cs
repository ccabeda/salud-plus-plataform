using System;

namespace Domain.Entities
{
    public class ClinicMedicine
    {
        public int Id { get; set; }

        // Clave foránea hacia clinica
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;

        // Clave foránea hacia medicamento
        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        // Datos propios del inventario de la clínica
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int MinStock { get; set; }

        public DateTime ExpirationDate { get; set; }
    }
}