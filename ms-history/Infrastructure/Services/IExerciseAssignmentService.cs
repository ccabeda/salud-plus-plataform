namespace Infrastructure.Services;

public interface IExerciseAssignmentService
{
    Task AssignExercisesAsync(CancellationToken cancellationToken);
}
