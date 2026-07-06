using Application.DTOs;
using Application.Interfaces.IHandlers;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Services;
using Application.UseCases.Patients.Commands;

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
                patient.Points = PatientLevelService.NormalizePoints(patient.Points + command.Points);
                patient.Level = PatientLevelService.ResolveLevelName(patient.Points);
            }

            _repositoryPatientCommand.UpdatePatients(patients);
            await _repositoryPatientCommand.SavePatientAsync();

            return patients.Select(patient => new PatientPointsResponse
            {
                PatientId = patient.Id,
                UserId = patient.UserId,
                Points = patient.Points,
                Level = patient.Level
            }).ToList();

        }
    }
}
