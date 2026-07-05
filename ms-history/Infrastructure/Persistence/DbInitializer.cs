using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infrastructure.Persistence;

public static class DbInitializer
{
    private static readonly ExerciseSeed[] ExerciseSeeds =
    [
        new(1, "Escribir 5 objetos", "El paciente debe escribir 5 objetos de su entorno.", "Psicología", "write_objects", 15),
        new(2, "Seleccionar ánimo del día", "El paciente selecciona su estado de ánimo con slider o emojis.", "Psicología", "select_mood", 10),
        new(3, "Caja de texto libre", "Responder preguntas abiertas en un campo de texto.", "Psicología", "free_text", 20),
        new(4, "Escribir 5 palabras claves", "Escribir 5 palabras antes de que termine un temporizador.", "Psicología", "write_keywords", 20),
        new(5, "Responder 3 preguntas de descanso", "Responder 3 preguntas numéricas sobre el descanso nocturno.", "Psicología", "sleep_questions", 10),
        new(6, "Soplar velitas", "Control de flujo de aire con registro de velitas y duración.", "Fonoaudiología", "blow_candles", 10),
        new(7, "Respiración diafragmática", "Práctica de respiración diafragmática con registro de repeticiones.", "Fonoaudiología", "diaphragmatic_breathing", 10),
        new(8, "Praxias faciales", "Checklist de movimientos de lengua, labios y mejillas.", "Fonoaudiología", "facial_praxis", 15),
        new(9, "Repetir palabras", "Repetición y verificación de palabras.", "Fonoaudiología", "repeat_words", 20),
        new(10, "Lengua contra paladar", "Timer de fuerza presionando la lengua contra el paladar.", "Fonoaudiología", "tongue_palate_press", 10),
        new(11, "Sonidos de animales", "Imitación de sonidos de animales mediante selección múltiple.", "Fonoaudiología", "animal_sounds", 15),
        new(12, "Nombrar imágenes de objetos", "Nombrar objetos uno por uno con puntaje final.", "Fonoaudiología", "name_objects", 20),
        new(13, "Completar frases", "Completar frases incompletas con texto breve.", "Fonoaudiología", "complete_sentences", 15),
        new(14, "Decir trabalenguas cortos", "Intentar trabalenguas y registrar dificultad.", "Fonoaudiología", "tongue_twisters", 15),
        new(15, "Diario de gratitud", "Registrar tres cosas positivas del día.", "Psicología", "gratitude_diary", 15),
        new(16, "Identificar emoción", "Elegir una emoción y explicar brevemente el motivo.", "Psicología", "identify_emotion", 15),
        new(17, "Flexo-extensión de rodilla sentado", "Registrar repeticiones de flexo-extensión de rodilla sentado.", "Kinesiología", "knee_flex_extension", 10),
        new(18, "Elevación de pierna recta acostado", "Cronometrar cuánto tiempo mantiene la pierna elevada.", "Kinesiología", "leg_raise", 15),
        new(19, "Puente de glúteos", "Registrar repeticiones y tiempo de mantención del puente de glúteos.", "Kinesiología", "glute_bridge", 15),
        new(20, "Isométricos de cuádriceps", "Cronometrar la contracción isométrica de cuádriceps.", "Kinesiología", "quadriceps_isometric", 10),
        new(21, "Sentadilla asistida", "Registrar repeticiones y series de sentadilla asistida con silla.", "Kinesiología", "assisted_squat", 15),
        new(22, "Plancha frontal modificada", "Cronometrar plancha frontal modificada con rodillas apoyadas.", "Kinesiología", "modified_plank", 20),
        new(23, "Caminata punta y talón", "Registrar caminata en punta, talón y pasos aproximados.", "Kinesiología", "tip_toe_heel_walk", 10),
        new(24, "Rotación externa de hombro con banda", "Registrar rotación externa de hombro con banda elástica.", "Kinesiología", "shoulder_external_rotation", 15),
        new(25, "Abrochar y desabrochar botones", "Cronometrar tiempos para abrochar y desabrochar botones.", "Terapia ocupacional", "button_fastening", 20),
        new(26, "Torre de vasos", "Apilar vasos descartables en torre y registrar el tiempo.", "Terapia ocupacional", "cup_tower", 15),
        new(27, "Trasvasar arroz o porotos", "Trasvasar granos entre recipientes y registrar herramienta y tiempo.", "Terapia ocupacional", "transfer_grains", 15),
        new(28, "Doblar ropa", "Doblar prendas y cronometrar el tiempo total.", "Terapia ocupacional", "fold_clothes", 10),
        new(29, "Abrir y cerrar frascos", "Practicar abrir y cerrar frascos de distintas dificultades.", "Terapia ocupacional", "open_close_jars", 15),
        new(30, "Atarse los cordones", "Cronometrar el atado de cordones y registrar el método.", "Terapia ocupacional", "tie_shoelaces", 20),
        new(31, "Recortar figuras con tijera", "Recortar figuras y opcionalmente subir una foto del resultado.", "Terapia ocupacional", "cut_figures", 20)
    ];

    public static void Initialize(AppDbContext context)
    {
        foreach (var exercise in ExerciseSeeds)
        {
            UpsertExercise(context, exercise);
        }

        foreach (var content in BuildContentSeeds())
        {
            UpsertExerciseContent(context, content);
        }
    }

    private static ContentSeed[] BuildContentSeeds()
    {
        return
        [
            new(1, JsonSerializer.Serialize(new
            {
                requiredCount = 5,
                prompt = "Escribí cinco objetos que tengas cerca."
            })),
            new(2, CreateConfiguration(5, new[]
            {
                new { value = 1, emoji = "😢", label = "Muy bajo" },
                new { value = 2, emoji = "😐", label = "Bajo" },
                new { value = 3, emoji = "🙂", label = "Neutral" },
                new { value = 4, emoji = "😊", label = "Bien" },
                new { value = 5, emoji = "😄", label = "Muy bien" }
            })),
            new(3, JsonSerializer.Serialize(new
            {
                prompt = "Escribí lo que quieras registrar hoy.",
                placeholder = "Tu respuesta...",
                minLength = 1
            })),
            new(4, JsonSerializer.Serialize(new
            {
                seconds = 30,
                requiredCount = 5,
                minCharacters = 3,
                prompt = "Escribí cinco palabras antes de que termine el tiempo."
            })),
            new(5, JsonSerializer.Serialize(new
            {
                questions = new[]
                {
                    new { key = "hours", label = "¿Cuántas horas dormiste?", min = 0, max = 24 },
                    new { key = "wakings", label = "¿Cuántas veces te despertaste?", min = 0, max = 20 },
                    new { key = "quality", label = "¿Cómo calificás tu descanso?", min = 1, max = 10 }
                }
            })),
            new(9, CreateConfiguration(5, new[]
            {
                new { text = "casa" },
                new { text = "mesa" },
                new { text = "sol" },
                new { text = "pelota" },
                new { text = "camino" },
                new { text = "flor" },
                new { text = "plaza" },
                new { text = "zapato" },
                new { text = "ventana" },
                new { text = "banana" }
            })),
            new(11, CreateConfiguration(6, new[]
            {
                new { text = "perro" },
                new { text = "gato" },
                new { text = "vaca" },
                new { text = "gallo" },
                new { text = "pato" },
                new { text = "oveja" },
                new { text = "caballo" },
                new { text = "cerdo" }
            })),
            new(12, CreateConfiguration(5, new[]
            {
                new { hint = "Objeto para tomar una bebida", expectedAnswer = "taza", icon = "bi-cup-hot" },
                new { hint = "Objeto para abrir una puerta", expectedAnswer = "llave", icon = "bi-key" },
                new { hint = "Objeto para sentarse", expectedAnswer = "silla", icon = "bi-layout-sidebar-inset" },
                new { hint = "Objeto para leer", expectedAnswer = "libro", icon = "bi-book" },
                new { hint = "Objeto para ver la hora", expectedAnswer = "reloj", icon = "bi-clock" },
                new { hint = "Objeto para llamar o enviar mensajes", expectedAnswer = "teléfono", icon = "bi-phone" },
                new { hint = "Objeto que se usa para iluminar", expectedAnswer = "lámpara", icon = "bi-lamp" },
                new { hint = "Objeto para llevar útiles o ropa", expectedAnswer = "mochila", icon = "bi-backpack" },
                new { hint = "Objeto redondo para jugar", expectedAnswer = "pelota", icon = "bi-circle" },
                new { hint = "Objeto que se usa para comer sopa", expectedAnswer = "cuchara", icon = "bi-spoon" },
                new { hint = "Objeto que se usa para pinchar comida", expectedAnswer = "tenedor", icon = "bi-fork-knife" },
                new { hint = "Objeto que se usa en el pie", expectedAnswer = "zapato", icon = "bi-bootstrap-reboot" },
                new { hint = "Objeto donde una persona duerme", expectedAnswer = "cama", icon = "bi-house-door" },
                new { hint = "Objeto para tomar agua", expectedAnswer = "vaso", icon = "bi-cup-straw" },
                new { hint = "Objeto para escribir con tinta", expectedAnswer = "lapicera", icon = "bi-pen" },
                new { hint = "Objeto para trabajar o estudiar con pantalla", expectedAnswer = "computadora", icon = "bi-laptop" },
                new { hint = "Objeto para mirar programas o películas", expectedAnswer = "televisor", icon = "bi-tv" },
                new { hint = "Objeto con ruedas y pedales", expectedAnswer = "bicicleta", icon = "bi-bicycle" },
                new { hint = "Objeto para cubrirse de la lluvia", expectedAnswer = "paraguas", icon = "bi-umbrella" },
                new { hint = "Objeto que ayuda a ver mejor", expectedAnswer = "anteojos", icon = "bi-eyeglasses" }
            })),
            new(13, CreateConfiguration(5, new[]
            {
                new { prompt = "Cuando tengo sed, tomo ___", expectedAnswer = "agua" },
                new { prompt = "Para abrir la puerta uso una ___", expectedAnswer = "llave" },
                new { prompt = "En invierno me abrigo con un ___", expectedAnswer = "abrigo" },
                new { prompt = "El perro ladra cuando escucha ___", expectedAnswer = "ruido" },
                new { prompt = "Para escribir en el cuaderno uso una ___", expectedAnswer = "lapicera" },
                new { prompt = "Antes de dormir me lavo los ___", expectedAnswer = "dientes" },
                new { prompt = "Cuando llueve uso un ___", expectedAnswer = "paraguas" },
                new { prompt = "La sopa se come con una ___", expectedAnswer = "cuchara" },
                new { prompt = "Para mirar la hora uso un ___", expectedAnswer = "reloj" },
                new { prompt = "Me siento en una ___ para descansar", expectedAnswer = "silla" },
                new { prompt = "El gato toma leche en un ___", expectedAnswer = "plato" },
                new { prompt = "Para cortar papel uso una ___", expectedAnswer = "tijera" },
                new { prompt = "Cuando hace calor prendo el ___", expectedAnswer = "ventilador" },
                new { prompt = "El pan se corta con un ___", expectedAnswer = "cuchillo" },
                new { prompt = "Para viajar en colectivo necesito una ___", expectedAnswer = "tarjeta" },
                new { prompt = "La pelota se patea con el ___", expectedAnswer = "pie" },
                new { prompt = "Para leer de noche prendo una ___", expectedAnswer = "lámpara" },
                new { prompt = "Guardo los útiles en la ___", expectedAnswer = "mochila" },
                new { prompt = "Para cepillarme uso un ___", expectedAnswer = "cepillo" },
                new { prompt = "El teléfono sirve para ___", expectedAnswer = "llamar" }
            })),
            new(14, CreateConfiguration(5, new[]
            {
                new { text = "Tres tristes tigres comen trigo." },
                new { text = "Pablito clavó un clavito." },
                new { text = "Como poco coco como." },
                new { text = "Pepe Pecas pica papas." },
                new { text = "Erre con erre guitarra, erre con erre barril." },
                new { text = "La bruja Maruja prepara burbujas." },
                new { text = "Pancha plancha con cuatro planchas." },
                new { text = "El cielo está enladrillado." },
                new { text = "Compré pocas copas, pocas copas compré." },
                new { text = "Si Sansón no sazona su salsa, le sale sosa." },
                new { text = "Coco come coco con calma." },
                new { text = "Rápido ruedan las ruedas del ferrocarril." },
                new { text = "Teresa trajo tizas tras tres tazas." },
                new { text = "El perro de Rita corre rápido." },
                new { text = "Me han dicho que has dicho un dicho." },
                new { text = "Clara clava clavos claros." },
                new { text = "Lola lava la lana lentamente." },
                new { text = "El hipopótamo hipo tiene hipo." },
                new { text = "Poquito a poquito Paquito empaca copitos." },
                new { text = "Nadie silba si Silvia no silba." }
            })),
            new(15, JsonSerializer.Serialize(new
            {
                requiredCount = 3,
                prompt = "Escribí tres cosas positivas de tu día.",
                placeholder = "Algo positivo..."
            })),
            new(16, CreateConfiguration(6, new[]
            {
                new { value = "alegria", emoji = "😊", label = "Alegría" },
                new { value = "tristeza", emoji = "😔", label = "Tristeza" },
                new { value = "enojo", emoji = "😠", label = "Enojo" },
                new { value = "miedo", emoji = "😟", label = "Miedo" },
                new { value = "calma", emoji = "😌", label = "Calma" },
                new { value = "ansiedad", emoji = "😰", label = "Ansiedad" }
            }))
        ];
    }

    private static string CreateConfiguration<T>(int itemsPerSession, T[] items)
    {
        return JsonSerializer.Serialize(new
        {
            itemsPerSession,
            items
        });
    }

    private static void UpsertExercise(AppDbContext context, ExerciseSeed exercise)
    {
        context.Database.ExecuteSqlInterpolated($@"
            IF EXISTS (SELECT 1 FROM Exercise WHERE Id = {exercise.Id})
            BEGIN
                UPDATE Exercise
                SET Name = {exercise.Name},
                    Description = {exercise.Description},
                    Category = {exercise.Category},
                    Type = {exercise.Type},
                    Score = {exercise.Score}
                WHERE Id = {exercise.Id}
            END
            ELSE
            BEGIN
                SET IDENTITY_INSERT Exercise ON;
                INSERT INTO Exercise (Id, Name, Description, Category, Type, Score)
                VALUES ({exercise.Id}, {exercise.Name}, {exercise.Description}, {exercise.Category}, {exercise.Type}, {exercise.Score});
                SET IDENTITY_INSERT Exercise OFF;
            END");
    }

    private static void UpsertExerciseContent(AppDbContext context, ContentSeed content)
    {
        context.Database.ExecuteSqlInterpolated($@"
            IF EXISTS (SELECT 1 FROM ExerciseContent WHERE ExerciseId = {content.ExerciseId})
            BEGIN
                UPDATE ExerciseContent
                SET Configuration = {content.Configuration}
                WHERE ExerciseId = {content.ExerciseId}
            END
            ELSE
            BEGIN
                INSERT INTO ExerciseContent (ExerciseId, Configuration)
                VALUES ({content.ExerciseId}, {content.Configuration});
            END");
    }

    private sealed record ExerciseSeed(int Id, string Name, string Description, string Category, string Type, int Score);

    private sealed record ContentSeed(int ExerciseId, string Configuration);
}
