using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.ClinicsMedicines.Queries
{
    public class GetMedicineStockQuery
    {
        public int ClinicId { get; set; }
        public int MedicineId { get; set; }


    }
}
