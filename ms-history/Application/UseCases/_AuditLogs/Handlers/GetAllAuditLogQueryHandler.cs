using Application.Interfaces.Handlers._AuditLogs;
using Application.Interfaces.Repositories;
using Application.UseCases._AuditLogs.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using Application.DTOs;
using System;

namespace Application.UseCases._AuditLogs.Handlers
{
    public class GetAllAuditLogQueryHandler : IGetAllAuditLogQueryHandler
    {
        private readonly IAuditLogRepository _repository;

        public GetAllAuditLogQueryHandler(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResultDto<AuditLog>> HandleAsync(GetAllAuditLogQuery query)
        {
            var (items, totalCount) = await _repository.GetFilteredAndPagedAsync(null, null, null, null, query.PageNumber, query.PageSize);
            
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