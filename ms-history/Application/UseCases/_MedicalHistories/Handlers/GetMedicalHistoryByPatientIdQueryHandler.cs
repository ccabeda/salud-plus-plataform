using Application.Interfaces.Handlers._IMedicalHistories;
using Application.Interfaces.Repositories;
using Application.UseCases._MedicalHistories.Queries;
using Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using System;

namespace Application.UseCases._MedicalHistories.Handlers
{
    public class GetMedicalHistoryByPatientIdQueryHandler : IGetMedicalHistoryByPatientIdQueryHandler
    {
        private readonly IMedicalHistoryRepository _repository;

        public GetMedicalHistoryByPatientIdQueryHandler(IMedicalHistoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResultDto<MedicalHistory>> HandleAsync(GetMedicalHistoryByPatientIdQuery query)
        {
            var (items, totalCount) = await _repository.GetPagedByPatientIdAsync(query.PatientId, query.PageNumber, query.PageSize);
            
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