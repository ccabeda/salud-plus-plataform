using Application.Interfaces.IRepository.ICommand;
using Domain.Entities;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories.Command;

public class RepositoryDisciplineCommand : IRepositoryDisciplineCommand
{
    private readonly ApplicationDbContext _context;

    public RepositoryDisciplineCommand(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Create(Discipline discipline) => await _context.Disciplines.AddAsync(discipline);

    public void Update(Discipline discipline) => _context.Disciplines.Update(discipline);

    public void Delete(Discipline discipline) => _context.Disciplines.Remove(discipline);

    public async Task Save() => await _context.SaveChangesAsync();
}
