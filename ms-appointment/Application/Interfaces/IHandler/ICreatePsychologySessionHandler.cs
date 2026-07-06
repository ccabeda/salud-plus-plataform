
using Application.UseCases.Sessions.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface ICreatePsychologySessionHandler
    {
        public Task<(Guid, Guid)> HandleAsync(Guid appointmentId, CreatePsychologySessionCommand command, CancellationToken ct = default);
    }
}
