namespace Application.UseCases._Exercises.Queries
{
    public class GetAllExerciseQuery 
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}