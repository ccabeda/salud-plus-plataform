using System;
using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class Medicine
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public Decimal Concentration { get; set; }

        public MedicineUnit Unit { get; set; }

        public string Description { get; set; } = string.Empty;

        public ICollection<ClinicMedicine> ClinicMedicines { get; set; } = [];

    }
}
