using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.ICommand;
using Application.Interfaces.IRepository.IQuery;
using Application.UseCases.Agendas.Commands;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.UseCases.Agendas.Handlers
{
    public class CreateProfessionalAgendaHandler : ICreateProfessionalAgendaHandler
    {
        private readonly IRepositoryAgendaCommand _repository;
        private readonly IRepositoryAgendaQuery _agendaQuery;

        public CreateProfessionalAgendaHandler(IRepositoryAgendaCommand repository, IRepositoryAgendaQuery agendaQuery)
        {
            _repository = repository;
            _agendaQuery = agendaQuery;
        }

        public async Task HandleAsync(int professionalId, List<CreateAgendaCommand>? commands, CancellationToken ct)
        {
            if (professionalId <= 0)
            {
                throw new BadRequestException("El profesional indicado no es válido.");
            }

            if (commands == null || !commands.Any())
            {
                throw new BadRequestException("Debe cargar al menos un horario de agenda.");
            }

            ValidateAgendaCommands(commands);

            foreach (var command in commands)
            {
                var overlapsExistingAgenda = await _agendaQuery.ExistsOverlappingAgendaAsync(
                    professionalId,
                    command.WeekDay,
                    command.StartHour,
                    command.EndHour,
                    ct);

                if (overlapsExistingAgenda)
                {
                    throw new ConflictException($"Ya existe una agenda para {GetDayLabel(command.WeekDay)} entre {command.StartHour:HH\\:mm} y {command.EndHour:HH\\:mm}.");
                }
            }

            List<Agenda> agendas = commands.Select(command => new Agenda
            {
                ProfessionalId = professionalId,
                WeekDay = command.WeekDay,
                StartHour = command.StartHour,
                EndHour = command.EndHour,
            }).ToList();

            await _repository.InsertAgendasAsync(agendas);
        }

        private static void ValidateAgendaCommands(List<CreateAgendaCommand> commands)
        {
            foreach (var command in commands)
            {
                if (!Enum.IsDefined(typeof(WeekDays), command.WeekDay))
                {
                    throw new BadRequestException("El día de atención indicado no es válido.");
                }

                if (command.StartHour >= command.EndHour)
                {
                    throw new BadRequestException($"La hora de inicio debe ser menor a la hora de fin para {GetDayLabel(command.WeekDay)}.");
                }
            }

            var overlappingCommand = commands
                .GroupBy(command => command.WeekDay)
                .SelectMany(group =>
                {
                    var orderedCommands = group.OrderBy(command => command.StartHour).ToList();
                    return orderedCommands.Zip(orderedCommands.Skip(1), (current, next) => new { Current = current, Next = next });
                })
                .FirstOrDefault(pair => pair.Current.EndHour > pair.Next.StartHour);

            if (overlappingCommand != null)
            {
                throw new BadRequestException($"Los horarios de {GetDayLabel(overlappingCommand.Current.WeekDay)} se superponen dentro de la agenda enviada.");
            }
        }

        private static string GetDayLabel(WeekDays weekDay)
        {
            return weekDay switch
            {
                WeekDays.Monday => "lunes",
                WeekDays.Tuesday => "martes",
                WeekDays.Wednesday => "miércoles",
                WeekDays.Thursday => "jueves",
                WeekDays.Friday => "viernes",
                WeekDays.Saturday => "sábado",
                WeekDays.Sunday => "domingo",
                _ => "el día indicado"
            };
        }
    }
}
