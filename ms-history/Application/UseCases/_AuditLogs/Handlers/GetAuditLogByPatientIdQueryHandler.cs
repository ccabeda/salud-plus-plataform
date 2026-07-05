using Application.Interfaces.Handlers._AuditLogs;
using Application.Interfaces.Repositories;
using Application.UseCases._AuditLogs.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using System;

namespace Application.UseCases._AuditLogs.Handlers
{
    public class GetAuditLogByPatientIdQueryHandler : IGetAuditLogByPatientIdQueryHandler
    {
        private readonly IAuditLogRepository _repository;

        public GetAuditLogByPatientIdQueryHandler(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResultDto<AuditLog>> HandleAsync(GetAuditLogByPatientIdQuery query)
        {
            var (items, totalCount) = await _repository.GetFilteredAndPagedAsync(null, null, query.PatientId, null, query.PageNumber, query.PageSize);
            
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