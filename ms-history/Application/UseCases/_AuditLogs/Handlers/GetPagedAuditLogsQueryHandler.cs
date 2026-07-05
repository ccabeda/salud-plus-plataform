using Application.DTOs;
using Application.Interfaces.Handlers._AuditLogs;
using Application.Interfaces.Repositories;
using Application.UseCases._AuditLogs.Queries;
using Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Application.UseCases._AuditLogs.Handlers
{
    public class GetPagedAuditLogsQueryHandler : IGetPagedAuditLogsQueryHandler
    {
        private readonly IAuditLogRepository _repository;

        public GetPagedAuditLogsQueryHandler(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResultDto<AuditLog>> HandleAsync(GetPagedAuditLogsQuery query)
        {
            var (items, totalCount) = await _repository.GetFilteredAndPagedAsync(
                query.Action,
                query.CreatedAt,
                query.UserId,
                query.EntityType,
                query.PageNumber,
                query.PageSize);

            return new PagedResultDto<AuditLog>
            {
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize),
                CurrentPage = query.PageNumber,
                PageSize = query.PageSize,
                Items = items
            };
        }
    }
}
