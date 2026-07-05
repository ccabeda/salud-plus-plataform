using Application.Interfaces.IRepository.ICommand;
using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Commands
{
    public class RepositoryAttachedFilesCommand : IRepositoryAttachedFilesCommand
    {
        private readonly AppDbContext _context;

        public RepositoryAttachedFilesCommand(AppDbContext context)
        {
            _context = context;
        }

        public async Task InsertFilesAsync(List<AttachedFile> files, CancellationToken ct)
        {
            await _context.AttachedFiles.AddRangeAsync(files);
            await _context.SaveChangesAsync();
        }
    }
}
