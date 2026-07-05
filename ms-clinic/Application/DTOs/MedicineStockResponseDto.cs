using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class MedicineStockResponseDto
    {
        public int MedicineId { get; set; }
        public string MedicineName { get; set; } = null!;
        public string ClinicName { get; set; } = null!;
        public int Stock { get; set; }
        public decimal Price { get; set; }

        public DateTime ExpirationDate { get; set; }

    }
}
