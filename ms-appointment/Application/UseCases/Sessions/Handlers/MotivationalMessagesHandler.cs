using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Domain.Entities;
using Domain.Enums;

namespace Application.UseCases.Sessions.Handlers
{
    public class MotivationalMessagesHandler : IMotivationalMessagesHandler
    {
        private readonly IWhatsAppService _whatsAppService;
        private readonly IMicroserviceUser _microserviceUser;
        private readonly IRepositorySessionQuery _repositorySessionQuery;
        private readonly IRepositorySessionCommand _repositorySessionCommand;

        public MotivationalMessagesHandler(
            IWhatsAppService whatsAppService, 
            IMicroserviceUser microserviceUser, 
            IRepositorySessionQuery repositorySessionQuery, 
            IRepositorySessionCommand repositorySessionCommand)
        {
            _whatsAppService = whatsAppService;
            _microserviceUser = microserviceUser;
            _repositorySessionQuery = repositorySessionQuery;
            _repositorySessionCommand = repositorySessionCommand;
        }
        public async Task HandleAsync(CancellationToken ct = default)
        {
            var token = await _microserviceUser.GetTokenAsync();

            var sessions = await _repositorySessionQuery.GetLastSessionForAllPatientsAsync(ct);

            var patientsIds = sessions.Select(s => s.PatientId).ToList();

            var patientsDictionary = await this.GetPatientsDictionary(patientsIds, token, ct);

            foreach (var session in sessions)
            {
                if (session.Session is not null && patientsDictionary.TryGetValue(session.PatientId, out var patient)) 
                {
                    var message = this.GetMessage(patient, session.Session);

                    await _whatsAppService.SendWhatsAppAsync(message);
                }
            }

            var sessionIds = sessions
                .Where(s => s.Session is not null)
                .Select(s => s.Session!.Id)
                .ToList();
            await _repositorySessionCommand.PatchSessionsAsync(sessionIds, ct);
        }

        private async Task<Dictionary<int, PatientDetailedData>> GetPatientsDictionary(List<int> ids, string token, CancellationToken ct)
        {
            var cleanList = new HashSet<int>(ids);
            var patientsIds = cleanList.ToList();

            var patientsData = await _microserviceUser.GetPatientDataFromPatientsIdsAsync(patientsIds, token);
            return patientsData.ToDictionary(p => p.PatientId);
        }

        private string GetMessage(PatientDetailedData patient, Session session)
        {
            var patientName = string.IsNullOrWhiteSpace(patient.FullName)
                ? "paciente"
                : patient.FullName;

            string introduccion = session.Discipline switch
            {
                SessionEnums.Disciplines.Kinesiology => $"¡Hola {patientName}! Pasamos a dejarte un mensaje sobre tu sesión de Kinesiología de hoy 🏃‍♂️",
                SessionEnums.Disciplines.OccupationalTherapy => $"¡Hola {patientName}! Queríamos felicitarte por el gran espacio de Terapia Ocupacional 🧠",
                SessionEnums.Disciplines.SpeechTherapy => $"¡Hola {patientName}! Nos alegra mucho tu compromiso en la sesión de Fonoaudiología 🗣️",
                SessionEnums.Disciplines.Psychology => $"¡Hola {patientName}! Valoramos mucho el espacio compartido hoy en tu sesión de Psicología 💬",
                _ => "¡Hola! Te dejamos novedades sobre tu última sesión. ✨"
            };

            string resultado = session.Result switch
            {
                SessionEnums.Result.Success => " Cumpliste con todos los objetivos planteados para el día de manera excelente.",
                SessionEnums.Result.Continue => " El camino del tratamiento sigue avanzando firmemente paso a paso.",
                SessionEnums.Result.Failure => " Aunque hoy fue un encuentro complejo y desafiante, valoramos mucho tu constancia.",
                _ => ""
            };

            string evolucion = session.GeneralEvolution switch
            {
                SessionEnums.GeneralEvolution.Improves => " ¡Es espectacular ver cómo vas mejorando semana tras semana! ¡A no aflojar! 🚀",
                SessionEnums.GeneralEvolution.Stable => " Mantenerse firme y estable es fundamental para consolidar tus logros. ¡Seguí así! 💪",
                SessionEnums.GeneralEvolution.Worsens => " Sabemos que hay baches en el proceso, el próximo encuentro lo revertiremos juntos. ❤️",
                _ => ""
            };

            return $"{introduccion}\n{resultado}\n{evolucion}";
        }
    }
}
