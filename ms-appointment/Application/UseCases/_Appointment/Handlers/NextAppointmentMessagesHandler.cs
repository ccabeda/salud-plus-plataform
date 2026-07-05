using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using Application.Interfaces.IService;
using Domain.Entities;

namespace Application.UseCases._Appointment.Handlers
{
    public class NextAppointmentMessagesHandler : INextAppointmentMessagesHandler
    {
        private readonly IRepositoryAppointmentQuery _repositoryAppointmentQuery;
        private readonly IMicroserviceUser _microserviceUser;
        private readonly IWhatsAppService _whatsAppService;

        public NextAppointmentMessagesHandler(IRepositoryAppointmentQuery query, IMicroserviceUser microserviceUser, IWhatsAppService whatsAppService)
        {
            _repositoryAppointmentQuery = query;
            _microserviceUser = microserviceUser;
            _whatsAppService = whatsAppService;
        }
         
        public async Task HandleAsync(CancellationToken ct)
        {
            var appointments = new List<Appointment>();
            var token = await _microserviceUser.GetTokenAsync();

            appointments = await _repositoryAppointmentQuery.GetAppointmentsForNotificationAsync(0, ct);
            await this.NotifyAboutAppointments(0, token, appointments, ct);

            appointments = await _repositoryAppointmentQuery.GetAppointmentsForNotificationAsync(1, ct);
            await this.NotifyAboutAppointments(1, token, appointments, ct);

            appointments = await _repositoryAppointmentQuery.GetAppointmentsForNotificationAsync(7, ct);
            await this.NotifyAboutAppointments(7, token, appointments, ct);
        }

        private async Task NotifyAboutAppointments(int inHowManyDays ,string token, List<Appointment> appointments, CancellationToken ct)
        {
            var patientsDictionary = await this.GetPatientsDictionary(appointments, token, ct);
            var professionalsDictionary = await this.GetProfessionalsDictionary(appointments, token, ct);

            var appointmentsByPatient = appointments.GroupBy(a => a.PatientId);

            foreach (var patientGroup in appointmentsByPatient)
            {
                int patientId = patientGroup.Key;

                if (!patientsDictionary.TryGetValue(patientId, out var patient)) continue;

                var message = this.GetMessage(inHowManyDays, patient, professionalsDictionary, patientGroup, ct);

                await _whatsAppService.SendWhatsAppAsync(message);
            }
        }

        private async Task<Dictionary<int, PatientDetailedData>> GetPatientsDictionary(List<Appointment> appointments, string token, CancellationToken ct) 
        {
            var patientsIdsDuplicated = appointments.Select(a => a.PatientId).ToList();
            var cleanList = new HashSet<int>(patientsIdsDuplicated);
            var patientsIds = cleanList.ToList();

            var patientsData = await _microserviceUser.GetPatientDataFromPatientsIdsAsync(patientsIds, token);
            return patientsData.ToDictionary(p => p.PatientId);
        }

        private async Task<Dictionary<int, ProfessionalDetailedData>> GetProfessionalsDictionary(List<Appointment> appointments, string token, CancellationToken ct)
        {
            var professionalsIdsDuplicated = appointments.Select(a => a.ProfessionalId).ToList();
            var cleanList = new HashSet<int>(professionalsIdsDuplicated);
            var professionalsIds = cleanList.ToList();

            var professionalsRequestData = new ProfessionalIdsByDisciplineResponse
            {
                Professionals = professionalsIds.Select(p => new ProfessionalByDisciplineResponse { ProfessionalId = p }).ToList()
            };

            var professionalsData = await _microserviceUser.GetProfessionalNamesFromProfessionalIdsAsync(professionalsRequestData, token);
            return professionalsData.ToDictionary(p => p.ProfessionalId);
        }

        private string GetMessage(int inHowManyDays, PatientDetailedData patient, Dictionary<int, ProfessionalDetailedData> professionalsDictionary, IGrouping<int, Appointment> patientGroup, CancellationToken ct) 
        {
            var cancelText = patient.Level switch
            {
                "Bronze" => "Recorda que por tu nivel 🥉Bronce *se te va a descontar 10 puntos* si lo haces dentro de las 24 hs previas.",
                "Silver" => "Recorda que por tu nivel 🥈Plata *se te va a descontar 10 puntos* si lo haces dentro de las 24 hs previas.",
                "Gold" => "Recorda que por tu nivel 🥇Oro *No se te van a descontar puntos* si lo haces dentro de las 24 hs previas.",
                "Platinum" => "Recorda que por tu nivel 💎Platino *No se te van a descontar puntos* si lo haces dentro de las 24 hs previas.",
                _ => "",
            };

            var appointmentsText = "";

            foreach (var appointment in patientGroup)
            {
                if (professionalsDictionary.TryGetValue(appointment.ProfessionalId, out var professional))
                {
                    appointmentsText += $"• Un turno de *{professional.SpecialityName}* con el Dr/a. *{professional.FullName}* a las {appointment.StartAt:HH:mm} hs.\n";
                }
            }

            var appointmentDay = patientGroup.First().StartAt;


            switch (inHowManyDays)
            {
                case 0:
                    return $"Hola {patient.FullName}! 👋\n" +
                            $"Te recordamos tus turnos para *HOY*: \n{appointmentsText}" +
                            "No faltes!💪 \nPara cancelar o reagendar podes llamar al número de tu clinica 📞\n" +
                            $"{cancelText}";
                case 1:
                    return $"Hola {patient.FullName}! 👋\n" +
                            $"Te recordamos tus turnos para *MAÑANA* {appointmentDay:dd/MM}: \n\n{appointmentsText}" +
                            "\nNo faltes!💪 \nPara cancelar o reagendar podes llamar al número de tu clinica 📞\n" +
                            $"{cancelText}"; ;
                case 7:
                    return $"Hola {patient.FullName}! 👋\n" +
                            $"Te recordamos tus turnos para el proximo {appointmentDay:dd/MM}: \n\n{appointmentsText}" +
                            "\nNo olvides completar tu ejercicio 💪 \nPara cancelar o reagendar podes llamar al número de tu clinica 📞\n";
                default:
                    return $"Hola {patient.FullName}! 👋\n" +
                            "No olvides que tienes turnos pendientes!" +
                            "\nNo faltes!💪 \nPara cancelar o reagendar podes llamar al número de tu clinica 📞\n";
            }
        }
    }
}
