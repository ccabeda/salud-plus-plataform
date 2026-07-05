using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Medicines.Commands
{
    public class CreateMedicineCommand
    {
        public string Name { get; set; } = string.Empty;

        public decimal Concentration { get; set; } // Nuevo
        public MedicineUnit Unit { get; set; }
        public string Description { get; set; } = string.Empty;

    }
}
