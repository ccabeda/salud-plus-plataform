using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using FuzzySharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.UseCases.Medicines.Handlers
{
    public class SearchMedicinesFuzzyHandler : ISearchMedicinesFuzzyHandler
    {
        private readonly IMedicineRepository _repository;

        public SearchMedicinesFuzzyHandler(IMedicineRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<MedicineAutocompleteResponseDto>> HandleAsync(string query, CancellationToken ct = default)
        {
            // Filtro anti-saturación: Si escribió menos de 3 letras, retornamos vacío
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 3)
            {
                return Enumerable.Empty<MedicineAutocompleteResponseDto>();
            }

            var allMedicines = await _repository.GetAllAsync(ct);
            var medicineNames = allMedicines.Select(m => m.Name).ToList();
            var fuzzyResults = Process.ExtractTop(
                query: query.Trim(),
                choices: medicineNames,
                limit: 5,
                cutoff: 60
            );

            return fuzzyResults
                .OrderByDescending(r => r.Score)
                .Select(r =>
                {
                    var medicine = allMedicines[r.Index];
                    return new MedicineAutocompleteResponseDto
                    {
                        Id = medicine.Id,
                        Name = medicine.Name,
                        Concentration = medicine.Concentration,
                        Unit = medicine.Unit,
                        MatchScore = r.Score
                    };
                });
        }
    }
}