using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pets_system;
using pets_system.Services; // Importar el namespace de los servicios

namespace pets_system.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VeterinariansController : ControllerBase
    {
        private readonly ILogger<VeterinariansController> _logger;
        private readonly IVeterinarianService _veterinarianService;

        public VeterinariansController(ILogger<VeterinariansController> logger, IVeterinarianService veterinarianService)
        {
            _logger = logger;
            _veterinarianService = veterinarianService;
        }

        /// <summary>
        /// Obtiene una lista de todos los veterinarios.
        /// </summary>
        /// <returns>Una lista de objetos Veterinarian.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Veterinarian>>> GetVeterinarians()
        {
            _logger.LogInformation("Getting all veterinarians.");
            return Ok(await _veterinarianService.GetAllVeterinariansAsync());
        }

        /// <summary>
        /// Obtiene un veterinario por su ID.
        /// </summary>
        /// <param name="id">El ID del veterinario a obtener.</param>
        /// <returns>Un objeto Veterinarian si se encuentra, de lo contrario, NotFound.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Veterinarian>> GetVeterinarian(int id)
        {
            var veterinarian = await _veterinarianService.GetVeterinarianByIdAsync(id);

            if (veterinarian == null)
            {
                _logger.LogWarning($"Veterinarian with ID {id} not found.");
                return NotFound();
            }

            _logger.LogInformation($"Getting veterinarian with ID {id}.");
            return Ok(veterinarian);
        }

        /// <summary>
        /// Crea un nuevo veterinario.
        /// </summary>
        /// <param name="newVeterinarian">El objeto Veterinarian a crear.</param>
        /// <returns>El veterinario creado con su ID.</returns>
        [HttpPost]
        public async Task<ActionResult<Veterinarian>> PostVeterinarian([FromBody] Veterinarian newVeterinarian)
        {
            if (newVeterinarian == null)
            {
                return BadRequest("Veterinarian data is null.");
            }

            var createdVeterinarian = await _veterinarianService.AddVeterinarianAsync(newVeterinarian);

            _logger.LogInformation($"Created new veterinarian with ID {createdVeterinarian.Id}.");
            return CreatedAtAction(nameof(GetVeterinarian), new { id = createdVeterinarian.Id }, createdVeterinarian);
        }

        /// <summary>
        /// Actualiza un veterinario existente.
        /// </summary>
        /// <param name="id">El ID del veterinario a actualizar.</param>
        /// <param name="updatedVeterinarian">El objeto Veterinarian con los datos actualizados.</param>
        /// <returns>NoContent si la actualización es exitosa, BadRequest o NotFound si falla.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVeterinarian(int id, [FromBody] Veterinarian updatedVeterinarian)
        {
            if (id != updatedVeterinarian.Id)
            {
                return BadRequest("Veterinarian ID mismatch.");
            }

            var existingVeterinarian = await _veterinarianService.GetVeterinarianByIdAsync(id);
            if (existingVeterinarian == null)
            {
                _logger.LogWarning($"Veterinarian with ID {id} not found for update.");
                return NotFound();
            }

            await _veterinarianService.UpdateVeterinarianAsync(updatedVeterinarian);

            _logger.LogInformation($"Updated veterinarian with ID {id}.");
            return NoContent();
        }

        /// <summary>
        /// Elimina un veterinario por su ID.
        /// </summary>
        /// <param name="id">El ID del veterinario a eliminar.</param>
        /// <returns>NoContent si la eliminación es exitosa, NotFound si el veterinario no existe.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVeterinarian(int id)
        {
            var result = await _veterinarianService.DeleteVeterinarianAsync(id);
            if (!result)
            {
                _logger.LogWarning($"Veterinarian with ID {id} not found for deletion.");
                return NotFound();
            }

            _logger.LogInformation($"Deleted veterinarian with ID {id}.");
            return NoContent();
        }
    }
}
