using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.ClinicsMedicines.Commands
{
    public class CreateClinicMedicineCommand
    {
        public int ClinicId { get; set; }
        public int MedicineId { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public int MinStock { get; set; }

        public DateTime ExpirationDate { get; set; }

    }
}
