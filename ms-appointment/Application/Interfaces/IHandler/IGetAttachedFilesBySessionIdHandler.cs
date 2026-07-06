using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandler
{
    public interface IGetAttachedFilesBySessionIdHandler
    {
        public Task<List<AttachedFileDto>?> HandleAsync(Guid sessionId, CancellationToken ct = default);
    }
}
