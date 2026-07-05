using Application.Interfaces;
using Application.UseCases.ClinicsMedicines.Commands;
using Application.UseCases.ClinicsMedicines.Handlers;
using Application.UseCases.ClinicsMedicines.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MS_User.Helpers;
using System.Security.Claims;

namespace MS_User.Controllers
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


        public ClinicMedicineController(IGetMedicineStockHandler getMedicineStockHandler, ICreateClinicMedicineHandler createHandler, IDeleteExpiredMedicinesHandler DeleteExpiredMedicineHandler, IDeleteClinicMedicineHandler deleteClinicMedicine, IExpiredMedicineNotificationHandler notificationHandler)
        {
            _getMedicineStockHandler = getMedicineStockHandler;
            _createHandler = createHandler;
            _deleteExpiredMedicineHandler = DeleteExpiredMedicineHandler;
            _deleteClinicMedicineHandler = deleteClinicMedicine;
            _notificationHandler = notificationHandler;

        }


        
        [HttpGet("{clinicId}/medicines/{medicineId}/stock")]
        [Authorize(Roles = "Admin,Secretary,ClinicService")]
        public async Task<IActionResult> GetMedicineStock([FromRoute] int clinicId,[FromRoute] int medicineId,CancellationToken ct)
        {
            try
            {
                // 1. Armamos la Query
                var query = new GetMedicineStockQuery
                {
                    ClinicId = clinicId,
                    MedicineId = medicineId
                };

                // 2. Ejecutamos el Handler
                var stockResult = await _getMedicineStockHandler.HandleAsync(query, ct);

                // 3. Devolvemos el resultado (si llega acá es porque el stock > 0)
                return Ok(stockResult);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                // Este es el caso cuando el medicamento no existe , devuelve 404 
                return NotFound(new { message = ex.Message }); 
            }

            catch (InvalidOperationException ex)
            {
                // devuelve 422 (Unprocessable Entity) "lo que buscas existe pero no se puede realizar la accion o estavacio"

                // por ejemplo hay un medicamento pero su stock es 0 
                return UnprocessableEntity(new { message = ex.Message });
            }
        }


        [HttpPost]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> CreateClinicMedicine([FromBody] CreateClinicMedicineCommand command, CancellationToken ct)
        {
            try
            {
                await _createHandler.CreateClinicMedicineAsync(command, ct);
                return CreatedAtAction(nameof(GetMedicineStock), new { clinicId = command.ClinicId, medicineId = command.MedicineId }, 
                    new { message = "Inventario creado exitosamente." }
                );
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        }



        [HttpDelete("expired/{clinicId}")]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> DeleteExpired(int clinicId, CancellationToken ct)
        {
            var requesterClinicId = User.GetClinicId();
            var requesterRole = User.FindFirstValue(ClaimTypes.Role);
            var isAdmin = string.Equals(requesterRole, "Admin", StringComparison.OrdinalIgnoreCase);
            if (!isAdmin && (requesterClinicId == -1 || requesterClinicId != clinicId))
            {
                return Forbid();
            }

            var deleted = await _deleteExpiredMedicineHandler.DeleteExpiredMedHandleAsync(clinicId, ct);


            if (!deleted)
            {
                return NotFound(new
                {
                    message = "No se encontraron medicamentos vencidos para eliminar."
                });
            }

            return NoContent();


        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Secretary")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            try
            {
                await _deleteClinicMedicineHandler.DeleteClinicMedicineHandleAsync(id, ct);
                return NoContent(); // Retorna 204 si el borrado fue exitoso
            }

            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"El medicamento con ID {id} no existe." });
            }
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
