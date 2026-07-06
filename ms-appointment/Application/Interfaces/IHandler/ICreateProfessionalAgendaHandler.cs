using Application.UseCases.Agendas.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface ICreateProfessionalAgendaHandler
    {
        public Task HandleAsync(int professionalId, List<CreateAgendaCommand>? command, CancellationToken ct);
    }
}
