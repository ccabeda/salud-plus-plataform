using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using Application.DTOs;
using System;

namespace Application.UseCases._MedicalHistories.Handlers
{
    public class GetAllMedicalHistoryQueryHandler : IGetAllMedicalHistoryQueryHandler
    {
        private readonly IMedicalHistoryRepository _repository;

        public GetAllMedicalHistoryQueryHandler(IMedicalHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResultDto<MedicalHistory>> HandleAsync(GetAllMedicalHistoryQuery query)
        {
            var (items, totalCount) = await _repository.GetPagedAsync(query.PageNumber, query.PageSize);
            
            return new PagedResultDto<MedicalHistory>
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