using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IPatientService
    {
        Task<List<PatientDetailedData>> GetPatientDataFromPatientsIdsAsync(List<int> patientsIds);

        Task AddPointsToPatientByIdAsync(int patientId, int points);

    }
}