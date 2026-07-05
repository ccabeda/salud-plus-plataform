using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IService
{
    public interface IMicroserviceUser
    {
        Task<List<ProfessionalData>> GetProfessionalIdsByDisciplineAsync(int disciplineId);
        public Task<List<ProfessionalDetailedData>> GetProfessionalNamesFromProfessionalIdsAsync(ProfessionalIdsByDisciplineResponse response, string? tokenInMemory = null);
        public Task<List<PatientData>> GetPatientNamesFromPatientsIdsAsync(List<int> patientsIds);
        public Task<List<PatientDetailedData>> GetPatientDataFromPatientsIdsAsync(List<int> patientsIds, string? tokenInMemory = null);
        public Task AddPointsToPatientByIdAsync(int patientId, int points, string? tokenInMemory = null);
        public Task AddPointsToPatientsByIdsAsync(List<int> patientIds, int points, string? tokenInMemory = null);
        public Task<PatientDetailedData> GetPatientPointsByUserIdAsync(int userId);




        public Task<string> GetTokenAsync();
        public Task<List<SecretaryDataDto>> GetSecretariesByClinicIdAsync(int clinicId, string? tokenInMemory = null);
        Task<decimal> GetSpecialityPriceByProfessionalIdAsync(int professionalId, string? tokenInMemory = null);
    }
}
