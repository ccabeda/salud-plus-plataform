using Application.Interfaces.IRepository.ICommand;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Commands
{
    public class RepositorySessionCommand : IRepositorySessionCommand
    {
        private readonly AppDbContext _context;

        public RepositorySessionCommand(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistSessionWithAppointmentId(Guid appointmentId, CancellationToken ct = default) =>
            await _context.Sessions.AnyAsync(s => s.AppointmentId == appointmentId, ct);

        public async Task<Guid> InsertSessionAsync(Session session, CancellationToken ct = default)
        {
            await _context.Sessions.AddAsync(session, ct);
            await _context.SaveChangesAsync(ct);

            return session.Id;
        }

        public async Task PatchSessionsAsync(List<Guid> sessions, CancellationToken ct = default)
        {
            await _context.Sessions
                .Where(s => sessions.Contains(s.Id) && !s.MotivationalMessage)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(s => s.MotivationalMessage, true), ct);
        }
    }
}
