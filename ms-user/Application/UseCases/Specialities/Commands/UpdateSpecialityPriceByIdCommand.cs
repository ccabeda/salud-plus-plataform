namespace Application.UseCases.Specialities.Commands;

public class UpdateSpecialityPriceByIdCommand
{
    public int Id { get; set; }
    public decimal Price { get; set; } = 0;
}
