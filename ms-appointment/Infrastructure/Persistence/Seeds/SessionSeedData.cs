using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Persistence.Seeds;

public static class SessionSeedData
{
    public static readonly Session[] Items =
    [
// ── Paciente 1 / Profesional 1 Kinesiologia ──
                new Session { Id = Guid.Parse("A0000001-0000-0000-0000-000000000001"), AppointmentId = Guid.Parse("00000001-0000-0000-0000-000000000001"), Discipline = SessionEnums.Disciplines.Kinesiology, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Improves, Observations = "Buena respuesta al tratamiento inicial." , MotivationalMessage = true},
                new Session { Id = Guid.Parse("A0000001-0000-0000-0000-000000000002"), AppointmentId = Guid.Parse("00000001-0000-0000-0000-000000000002"), Discipline = SessionEnums.Disciplines.Kinesiology, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Improves, Observations = "Continúa mejorando el rango de movimiento." , MotivationalMessage = true},
                new Session { Id = Guid.Parse("A0000001-0000-0000-0000-000000000003"), AppointmentId = Guid.Parse("00000001-0000-0000-0000-000000000003"), Discipline = SessionEnums.Disciplines.Kinesiology, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Stable, Observations = "Evolucion estable, mantiene logros." , MotivationalMessage = true},
                new Session { Id = Guid.Parse("A0000001-0000-0000-0000-000000000004"), AppointmentId = Guid.Parse("00000001-0000-0000-0000-000000000004"), Discipline = SessionEnums.Disciplines.Kinesiology, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Worsens, Observations = "Leve regresion, posible sobrecarga muscular." , MotivationalMessage = false },
                new Session { Id = Guid.Parse("A0000001-0000-0000-0000-000000000005"), AppointmentId = Guid.Parse("00000001-0000-0000-0000-000000000005"), Discipline = SessionEnums.Disciplines.Kinesiology, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Improves, Observations = "Recuperacion notoria tras ajuste de carga." , MotivationalMessage = true},
                new Session { Id = Guid.Parse("A0000001-0000-0000-0000-000000000006"), AppointmentId = Guid.Parse("00000001-0000-0000-0000-000000000006"), Discipline = SessionEnums.Disciplines.Kinesiology, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Stable, Observations = "Paciente estabilizado, objetivos encaminados." , MotivationalMessage = true },

                // ── Paciente 2 / Profesional 2 Terapia Ocupacional ──
                new Session { Id = Guid.Parse("A0000002-0000-0000-0000-000000000001"), AppointmentId = Guid.Parse("00000002-0000-0000-0000-000000000001"), Discipline = SessionEnums.Disciplines.OccupationalTherapy, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Improves, Observations = "Mejora en actividades de vida diaria." , MotivationalMessage = true},
                new Session { Id = Guid.Parse("A0000002-0000-0000-0000-000000000002"), AppointmentId = Guid.Parse("00000002-0000-0000-0000-000000000002"), Discipline = SessionEnums.Disciplines.OccupationalTherapy, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Improves, Observations = "Progreso en motricidad fina." , MotivationalMessage = true},
                new Session { Id = Guid.Parse("A0000002-0000-0000-0000-000000000003"), AppointmentId = Guid.Parse("00000002-0000-0000-0000-000000000003"), Discipline = SessionEnums.Disciplines.OccupationalTherapy, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Stable, Observations = "Mantenimiento de habilidades adquiridas." , MotivationalMessage = true},
                new Session { Id = Guid.Parse("A0000002-0000-0000-0000-000000000004"), AppointmentId = Guid.Parse("00000002-0000-0000-0000-000000000004"), Discipline = SessionEnums.Disciplines.OccupationalTherapy, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Worsens, Observations = "Dificultad aumentada en tareas cognitivas." , MotivationalMessage = true},
                new Session { Id = Guid.Parse("A0000002-0000-0000-0000-000000000005"), AppointmentId = Guid.Parse("00000002-0000-0000-0000-000000000005"), Discipline = SessionEnums.Disciplines.OccupationalTherapy, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Improves, Observations = "Retoma la mejora tras refuerzo de estrategias." , MotivationalMessage = false},
                new Session { Id = Guid.Parse("A0000002-0000-0000-0000-000000000006"), AppointmentId = Guid.Parse("00000002-0000-0000-0000-000000000006"), Discipline = SessionEnums.Disciplines.OccupationalTherapy, Result = SessionEnums.Result.Continue, GeneralEvolution = SessionEnums.GeneralEvolution.Stable, Observations = "Independencia funcional consolidada." , MotivationalMessage = true }
    ];
}
