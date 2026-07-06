using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases.Agendas.Handlers
{
    public class GetAgendaTotalHandler : IGetAgendaTotalHandler
    {
        private readonly IRepositoryAgendaQuery _repository;
        public GetAgendaTotalHandler(IRepositoryAgendaQuery repository)
        {
            _repository = repository;
        }
        public async Task<List<AgendaDto>> GetAgendaTotalAsync(CancellationToken ct)
        {
            return await _repository.GetAgendaTotalAsync(ct);
        }
    }
}
