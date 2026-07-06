using Application.Interfaces;
using Application.UseCases.ClinicsMedicines.Commands;
using Application.UseCases.ClinicsMedicines.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MS_Clinic.Helpers;

namespace MS_Clinic.Controllers
{
    [ApiController]
    [Route("api/v1/clinic-medicines")]
    public class ClinicMedicineController : ControllerBase
    {
        private readonly IGetMedicineStockHandler _getMedicineStockHandler;
        private readonly ICreateClinicMedicineHandler _createHandler;
        private readonly IDeleteExpiredMedicinesHandler _deleteExpiredMedicineHandler;
        private readonly IDeleteClinicMedicineHandler _deleteClinicMedicineHandler;
        private readonly IExpiredMedicineNotificationHandler _notificationHandler;

        public ClinicMedicineController(
            IGetMedicineStockHandler getMedicineStockHandler,
            ICreateClinicMedicineHandler createHandler,
            IDeleteExpiredMedicinesHandler deleteExpiredMedicineHandler,
            IDeleteClinicMedicineHandler deleteClinicMedicine,
            IExpiredMedicineNotificationHandler notificationHandler)
        {
            _getMedicineStockHandler = getMedicineStockHandler;
            _createHandler = createHandler;
            _deleteExpiredMedicineHandler = deleteExpiredMedicineHandler;
            _deleteClinicMedicineHandler = deleteClinicMedicine;
            _notificationHandler = notificationHandler;
        }

        [HttpGet("{clinicId}/medicines/{medicineId}/stock")]
        [Authorize(Roles = "Admin,Secretary,ClinicService")]
        public async Task<IActionResult> GetMedicineStock([FromRoute] int clinicId, [FromRoute] int medicineId, CancellationToken ct)
        {
            var query = new GetMedicineStockQuery
            {
                ClinicId = clinicId,
                MedicineId = medicineId
            };

            var stockResult = await _getMedicineStockHandler.HandleAsync(query, ct);
            return Ok(stockResult);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> CreateClinicMedicine([FromBody] CreateClinicMedicineCommand command, CancellationToken ct)
        {
            await _createHandler.HandleAsync(command, ct);

            return CreatedAtAction(
                nameof(GetMedicineStock),
                new { clinicId = command.ClinicId, medicineId = command.MedicineId },
                new { message = "Inventario creado exitosamente." });
        }

        [HttpDelete("expired/{clinicId}")]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> DeleteExpired(int clinicId, CancellationToken ct)
        {
            User.EnsureCanAccessClinic(clinicId);
            await _deleteExpiredMedicineHandler.HandleAsync(clinicId, ct);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _deleteClinicMedicineHandler.HandleAsync(id, ct);
            return NoContent();
        }

        [HttpPost("test-notifications")]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> TestNotifications(CancellationToken ct)
        {
            await _notificationHandler.NotifyExpiredMedicinesAsync(ct);

            return Ok(new
            {
                message = "Proceso ejecutado correctamente"
            });
        }
    }
}
