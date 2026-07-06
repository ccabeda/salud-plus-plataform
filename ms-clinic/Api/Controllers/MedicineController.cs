using Microsoft.AspNetCore.Mvc;
using Application.Interfaces;
using Application.UseCases.Medicines.Commands;
using Microsoft.AspNetCore.Authorization;

namespace MS_Clinic.Controllers
{
    [ApiController]
    [Route("api/v1/medicines")]
    public class MedicineController : ControllerBase
    {
        private readonly ICreateMedicineHandler _createMedicineHandler;
        private readonly IGetMedicineByIdHandler _getMedicineByIdHandler;
        private readonly IGetAllMedicinesHandler _getAllMedicinesHandler;
        private readonly ISearchMedicinesFuzzyHandler _searchMedicinesFuzzyHandler;

        public MedicineController(
            ICreateMedicineHandler createHandler,
            IGetMedicineByIdHandler getHandler,
            IGetAllMedicinesHandler getAllMedicinesHandler,
            ISearchMedicinesFuzzyHandler searchMedicinesFuzzyHandler)
        {
            _createMedicineHandler = createHandler;
            _getMedicineByIdHandler = getHandler;
            _getAllMedicinesHandler = getAllMedicinesHandler;
            _searchMedicinesFuzzyHandler = searchMedicinesFuzzyHandler;
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> CreateMedicine([FromBody] CreateMedicineCommand command, CancellationToken ct)
        {
            var medicineResponseDto = await _createMedicineHandler.HandleAsync(command, ct);
            return CreatedAtAction(nameof(GetById), new { id = medicineResponseDto.Id }, medicineResponseDto);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Secretary,ClinicService")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var medicines = await _getAllMedicinesHandler.HandleAsync(ct);
            return Ok(medicines);
        }

        [HttpGet("autocomplete-fuzzy")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchMedicinesFuzzy([FromQuery] string query, CancellationToken ct)
        {
            var results = await _searchMedicinesFuzzyHandler.HandleAsync(query, ct);
            return Ok(results);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Secretary,ClinicService")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var medicine = await _getMedicineByIdHandler.HandleAsync(id, ct);
            return Ok(medicine);
        }
    }
}
