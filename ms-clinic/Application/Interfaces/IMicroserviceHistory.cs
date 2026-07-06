using Application.DTOs;

namespace Application.Interfaces;

public interface IMicroserviceHistory
{
    Task CreateAuditLogAsync(PaymentAuditDto audit, int clinicId);
}
