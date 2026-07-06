namespace Infrastructure.Persistence.Seeds;

internal static class IdentitySeedData
{
    public static readonly (int Id, string Name, string Description)[] CoreDisciplines =
    [
        (1, "Kinesiologia", "Rehabilitacion fisica y seguimiento funcional."),
        (2, "Terapia Ocupacional", "Evaluacion y tratamiento para mejorar la autonomia funcional."),
        (3, "Fonoaudiologia", "Evaluacion y tratamiento de comunicacion, voz y deglucion."),
        (4, "Psicologia", "Acompanamiento psicologico y evaluacion clinica.")
    ];

    public static readonly (int Id, int DisciplineId, string Name, string Description, decimal Price)[] CoreSpecialities =
    [
        (1, 1, "Kinesiologia funcional", "Rehabilitacion y seguimiento funcional.", 30000.00m),
        (2, 2, "Terapia ocupacional clinica", "Intervenciones para autonomia y actividades diarias.", 30000),
        (3, 3, "Fonoaudiologia clinica", "Tratamiento de lenguaje, voz y deglucion.", 40000),
        (4, 4, "Psicologia clinica", "Evaluacion y acompanamiento psicologico.", 35000),
        (5, 1, "Kinesiología Neurológica", "Rehabilitación en pacientes con accidentes cerebrovasculares (ACV), lesiones medulares, Parkinson u otras afecciones del sistema nervioso.", 40000),
        (6, 2, "Rehabilitación Integral", "Enfocada en la recuperación funcional de personas con secuelas neurológicas (ACV, traumatismos, lesiones medulares), musculoesqueléticas o amputaciones.", 35000),
        (7, 3, "Rehabilitación Auditiva", "Adaptación de audífonos, implantes cocleares y entrenamiento auditivo para personas con hipoacusia.", 40000),
        (8, 4, "Rehabilitación Cognitiva", "Terapias enfocadas en la recuperación o compensación del lenguaje y las habilidades de pensamiento.", 45000)
    ];

    public static readonly (int Id, string Email, string Name, string Surname, string Phone, int SpecialityId, string Licence)[] CoreProfessionals =
    [
        (1, "kinesiologo@salud.com", "Laura", "Kinesiologa", "3511000001", 1, "KIN-1001"),
        (2, "terapeuta.ocupacional@salud.com", "Martin", "Terapeuta", "3511000002", 2, "TO-1002"),
        (3, "fonoaudiologa@salud.com", "Sofia", "Fonoaudiologa", "3511000003", 3, "FON-1003"),
        (4, "psicologa@salud.com", "Valentina", "Psicologa", "3511000004", 4, "PSI-1004"),
        (5, "kinesiologo2@salud.com", "Luisa", "Kinesiologa", "3511000001", 1, "KIN-1002"),
        (6, "terapeuta.ocupacional2@salud.com", "Martina", "Terapeuta", "3511000002", 2, "TO-1003"),
        (7, "fonoaudiologa2@salud.com", "Josefina", "Fonoaudiologa", "3511000003", 3, "FON-1004"),
        (8, "psicologa2@salud.com", "Valentin", "Psicologa", "3511000004", 4, "PSI-1005"),
        (9, "kinesiologo3@salud.com", "Luisana", "Kinesiologa", "3511000001", 5, "KIN-1004"),
        (10, "terapeuta.ocupacional3@salud.com", "Marta", "Terapeuta", "3511000002", 6, "TO-1005"),
        (11, "fonoaudiologa3@salud.com", "Jose", "Fonoaudiologa", "3511000003", 7, "FON-1006"),
        (12, "psicologa3@salud.com", "Valeria", "Psicologa", "3511000004", 8, "PSI-1007")
    ];

    public static readonly (string Email, string Name, string Surname, string Phone) CoreSecretary =
        ("secretaria@salud.com", "Secretaria", "Local", "3511000099");

    public static readonly (string Email, string Name, string Surname, string Phone) ClinicServiceUser =
        ("clinic_service@salud.com", "Clinic", "Service", "0000000000");

    public static readonly (string Email, string Name, string Surname, string Phone, int ClinicId)[] CoreClinicWorkers =
    [
        ("appointment_c1@salud.com", "Appointment Worker", "Clinica 1", "0000000001", 1),
        ("history_c1@salud.com", "History Worker", "Clinica 1", "0000000002", 1),
        ("appointment_c2@salud.com", "Appointment Worker", "Clinica 2", "0000000003", 2),
        ("history_c2@salud.com", "History Worker", "Clinica 2", "0000000004", 2)
    ];

    public static readonly (string Email, string Name, string Surname, string Phone, int ClinicId, DateTime BirthDate, string HealthInsurance)[] CorePatients =
    [
        ("paciente.juan@salud.com", "Juan", "Perez", "3512000001", 1, new DateTime(1988, 4, 12), "OSDE"),
        ("paciente.ana@salud.com", "Ana", "Gomez", "3512000002", 1, new DateTime(1995, 9, 23), "Swiss Medical"),
        ("paciente.lucia@salud.com", "Lucia", "Fernandez", "3512000003", 2, new DateTime(1979, 1, 8), "Galeno"),
        ("paciente.mateo@salud.com", "Mateo", "Rodriguez", "3512000004", 2, new DateTime(2012, 6, 17), "Medife")
    ];

}
