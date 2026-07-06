namespace Application.DTOs
{
    public class UpdatePatientsPointsByUserIdsRequest
    {
        public List<int> UserIds { get; set; } = new();
        public int Points { get; set; }
    }
}
