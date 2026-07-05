using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IMicroserviceHistory
    {
        Task CreateAuditLogAsync(PaymentAuditDto audit, int clinicId = 1);

    }
}
