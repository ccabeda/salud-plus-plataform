using Application.DTOs;

namespace Application.Interfaces.IServices;

public interface IAuditLogService
{
    Task<HttpResponseMessage> createAuditLog(CreateAuditLogRequest LogRequest);
}
