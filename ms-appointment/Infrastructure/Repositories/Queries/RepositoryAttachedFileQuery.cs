using Application.Interfaces.IRepository.IQuery;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Queries
{
    public class RepositoryAttachedFileQuery : IRepositoryAttachedFileQuery
    {
        private readonly AppDbContext _context;

        public RepositoryAttachedFileQuery(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AttachedFile>> GetAllBySessionIdAsync(Guid sessionId, CancellationToken ct)
        {
            return await _context.AttachedFiles
                .AsNoTracking()
                .Where(a => a.SessionId == sessionId)
                .ToListAsync();
        }
    }

}
