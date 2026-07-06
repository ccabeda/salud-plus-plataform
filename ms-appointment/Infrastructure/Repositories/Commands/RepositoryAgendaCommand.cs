using Application.Interfaces.IRepository.ICommand;
using Application.UseCases.Agendas.Commands;
using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Commands
{
    public class RepositoryAgendaCommand : IRepositoryAgendaCommand
    {
        private readonly AppDbContext _context;

        public RepositoryAgendaCommand(AppDbContext context)
        {
            _context = context;
        }

        public async Task InsertAgendasAsync(List<Agenda> agendas)
        { 
            await _context.Agendas.AddRangeAsync(agendas);
            await _context.SaveChangesAsync();
        }
    }
}
