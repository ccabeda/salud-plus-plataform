using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface INextAppointmentMessagesHandler
    {
        public Task HandleAsync(CancellationToken ct);
    }
}
