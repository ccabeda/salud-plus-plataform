using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Patients.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Patients.Handlers
{
    public class UpdatePatientsPointsByUserIdsCommandHandler : IUpdatePatientsPointsByUserIdsCommandHandler
    {
        private readonly IRepositoryPatientQuery _repositoryPatientQuery;
        private readonly IRepositoryPatientCommand _repositoryPatientCommand;

        public UpdatePatientsPointsByUserIdsCommandHandler(
            IRepositoryPatientQuery repositoryPatientQuery,
            IRepositoryPatientCommand repositoryPatientCommand)
        {
            _repositoryPatientQuery = repositoryPatientQuery;
            _repositoryPatientCommand = repositoryPatientCommand;
        }

        public async Task<List<PatientPointsResponse>> Handle(UpdatePatientsPointsByUserIdsCommand command)
        {
            if (command.UserIds == null || !command.UserIds.Any())
                throw new ArgumentException("Debe enviar al menos un id de usuario.");

            var validUserIds = command.UserIds
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (!validUserIds.Any())
                throw new ArgumentException("No hay ids de usuario válidos.");

            var patients = await _repositoryPatientQuery.GetEntitiesByUserIds(validUserIds);

            if (!patients.Any())
                throw new KeyNotFoundException("No se encontraron pacientes para los ids enviados.");
            foreach (var patient in patients)
            {
                patient.Points += command.Points;

                if (patient.Points < 0)
                    patient.Points = 0;

                patient.Level = CalculatePatientLevel(patient.Points);
            }

            await _repositoryPatientCommand.UpdatePatientsAsync(patients);
            await _repositoryPatientCommand.SavePatientAsync();

            return patients.Select(patient => new PatientPointsResponse
            {
                PatientId = patient.Id,
                UserId = patient.UserId,
                Points = patient.Points,
                Level = patient.Level
            }).ToList();

        }
        
        private static string CalculatePatientLevel(int points)
        {
            if (points <= 100)
                return "Bronze";

            if (points <= 300)
                return "Silver";

            if (points <= 600)
                return "Gold";

            return "Platinum";
        }
    }
}