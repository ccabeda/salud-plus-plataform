using Application.DTOs;
using Application.Interfaces.IHandler;
using Application.Interfaces.IRepository.IQuery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCases._Agenda.Handlers
{
    public class GetAgendaByProfessionalIdHandler : IGetAgendaByProfessionalIdHandler
    {
        private readonly IRepositoryAgendaQuery _repository;
        public GetAgendaByProfessionalIdHandler(IRepositoryAgendaQuery repository)
        {
            _repository = repository;
        }
        public async Task<List<AgendaDto>> GetByProfessionalIdAsync(int professionalId, CancellationToken ct)
        {
            if (professionalId <= 0)
                throw new ArgumentException("El id del profesional es inválido.");

            return await _repository.GetByProfessionalIdAsync(professionalId, ct);
        }
    }
}
