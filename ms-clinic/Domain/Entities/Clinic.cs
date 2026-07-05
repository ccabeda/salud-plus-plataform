using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Clinic
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        // ID lógico al Microservicio de Usuarios 
        public int AdminId { get; set; }

        // Relación interna: Una clínica maneja una lista de medicamentos con su stock
        public ICollection<ClinicMedicine> ClinicMedicines { get; set; } = [];

        public ICollection<Payment> Payments { get; set; } = [];
    }
}
