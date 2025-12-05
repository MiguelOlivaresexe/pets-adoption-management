using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pets_system;
using pets_system.Services; // Importar el namespace de los servicios

namespace pets_system.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OwnersController : ControllerBase
    {
        private readonly ILogger<OwnersController> _logger;
        private readonly IOwnerService _ownerService;

        public OwnersController(ILogger<OwnersController> logger, IOwnerService ownerService)
        {
            _logger = logger;
            _ownerService = ownerService;
        }

        /// <summary>
        /// Obtiene una lista de todos los propietarios.
        /// </summary>
        /// <returns>Una lista de objetos Owner.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Owner>>> GetOwners()
        {
            _logger.LogInformation("Getting all owners.");
            return Ok(await _ownerService.GetAllOwnersAsync());
        }

        /// <summary>
        /// Obtiene un propietario por su ID.
        /// </summary>
        /// <param name="id">El ID del propietario a obtener.</param>
        /// <returns>Un objeto Owner si se encuentra, de lo contrario, NotFound.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Owner>> GetOwner(int id)
        {
            var owner = await _ownerService.GetOwnerByIdAsync(id);

            if (owner == null)
            {
                _logger.LogWarning($"Owner with ID {id} not found.");
                return NotFound();
            }

            _logger.LogInformation($"Getting owner with ID {id}.");
            return Ok(owner);
        }

        /// <summary>
        /// Crea un nuevo propietario.
        /// </summary>
        /// <param name="newOwner">El objeto Owner a crear.</param>
        /// <returns>El propietario creado con su ID.</returns>
        [HttpPost]
        public async Task<ActionResult<Owner>> PostOwner([FromBody] Owner newOwner)
        {
            if (newOwner == null)
            {
                return BadRequest("Owner data is null.");
            }

            var createdOwner = await _ownerService.AddOwnerAsync(newOwner);

            _logger.LogInformation($"Created new owner with ID {createdOwner.Id}.");
            return CreatedAtAction(nameof(GetOwner), new { id = createdOwner.Id }, createdOwner);
        }

        /// <summary>
        /// Actualiza un propietario existente.
        /// </summary>
        /// <param name="id">El ID del propietario a actualizar.</param>
        /// <param name="updatedOwner">El objeto Owner con los datos actualizados.</param>
        /// <returns>NoContent si la actualización es exitosa, BadRequest o NotFound si falla.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOwner(int id, [FromBody] Owner updatedOwner)
        {
            if (id != updatedOwner.Id)
            {
                return BadRequest("Owner ID mismatch.");
            }

            var existingOwner = await _ownerService.GetOwnerByIdAsync(id);
            if (existingOwner == null)
            {
                _logger.LogWarning($"Owner with ID {id} not found for update.");
                return NotFound();
            }

            await _ownerService.UpdateOwnerAsync(updatedOwner);

            _logger.LogInformation($"Updated owner with ID {id}.");
            return NoContent();
        }

        /// <summary>
        /// Elimina un propietario por su ID.
        /// </summary>
        /// <param name="id">El ID del propietario a eliminar.</param>
        /// <returns>NoContent si la eliminación es exitosa, NotFound si el propietario no existe.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOwner(int id)
        {
            var result = await _ownerService.DeleteOwnerAsync(id);
            if (!result)
            {
                _logger.LogWarning($"Owner with ID {id} not found for deletion.");
                return NotFound();
            }

            _logger.LogInformation($"Deleted owner with ID {id}.");
            return NoContent();
        }
    }
}
