using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UserDetailResponse
    {

        public int Id { get; set; }
        public int ClinicId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string? HealthInsurance { get; set; }
        public int? Points { get; set; }
        public string? Level { get; set; }
        public int? SpecialityId { get; set; }
        public int? ProfessionalId { get; set; }
        public string? Licence { get; set; }



    }
}
