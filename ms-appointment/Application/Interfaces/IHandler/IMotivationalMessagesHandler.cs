using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IMotivationalMessagesHandler 
    {
        public Task HandleAsync(CancellationToken ct = default);
    }
}
