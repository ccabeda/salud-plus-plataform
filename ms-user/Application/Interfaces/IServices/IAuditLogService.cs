using Application.DTOs;

namespace Application.Interfaces.IServices;

public interface IAuditLogService
{
    Task CreateAuditLog(CreateAuditLogRequest logRequest);
}
