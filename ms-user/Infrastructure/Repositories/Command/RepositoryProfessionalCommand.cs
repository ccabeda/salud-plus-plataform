using Application.Interfaces.IRepository.ICommand;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Command;

public class RepositoryProfessionalCommand : IRepositoryProfessionalCommand
{
    private readonly ApplicationDbContext _context;

    public RepositoryProfessionalCommand(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Create(Professional professional) => await _context.Professionals.AddAsync(professional);

    public async Task<Professional?> GetByUserId(int userId)
    {
        return await _context.Professionals.FirstOrDefaultAsync(professional => professional.UserId == userId);
    }

    public async Task Save() => await _context.SaveChangesAsync();
}
