using Microsoft.AspNetCore.Mvc;
using pets_system; // Importar el namespace donde se encuentra la clase Pet
using pets_system.Services; // Importar el namespace de los servicios

namespace pets_system.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PetsController : ControllerBase
    {
        private readonly ILogger<PetsController> _logger;
        private readonly IPetService _petService;

        public PetsController(ILogger<PetsController> logger, IPetService petService)
        {
            _logger = logger;
            _petService = petService;
        }

        /// <summary>
        /// Obtiene una lista de todas las mascotas.
        /// </summary>
        /// <returns>Una lista de objetos Pet.</returns>
        [HttpGet]
        public async Task<IEnumerable<Pet>> Get()
        {
            _logger.LogInformation("Getting all pets.");
            return await _petService.GetAllPetsAsync();
        }

        /// <summary>
        /// Obtiene una mascota por su ID.
        /// </summary>
        /// <param name="id">El ID de la mascota a obtener.</param>
        /// <returns>Un objeto Pet si se encuentra, de lo contrario, NotFound.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Pet>> Get(int id)
        {
            var pet = await _petService.GetPetByIdAsync(id);
            if (pet == null)
            {
                _logger.LogWarning($"Pet with ID {id} not found.");
                return NotFound();
            }
            _logger.LogInformation($"Getting pet with ID {id}.");
            return pet;
        }

        /// <summary>
        /// Crea una nueva mascota.
        /// </summary>
        /// <param name="newPet">El objeto Pet a crear.</param>
        /// <returns>La mascota creada con su ID.</returns>
        [HttpPost]
        public async Task<ActionResult<Pet>> Post([FromBody] Pet newPet)
        {
            if (newPet == null)
            {
                return BadRequest("Pet data is null.");
            }

            var createdPet = await _petService.AddPetAsync(newPet);
            _logger.LogInformation($"Created new pet with ID {createdPet.Id}.");
            return CreatedAtAction(nameof(Get), new { id = createdPet.Id }, createdPet);
        }

        /// <summary>
        /// Actualiza una mascota existente.
        /// </summary>
        /// <param name="id">El ID de la mascota a actualizar.</param>
        /// <param name="updatedPet">El objeto Pet con los datos actualizados.</param>
        /// <returns>NoContent si la actualización es exitosa, BadRequest o NotFound si falla.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Pet updatedPet)
        {
            if (updatedPet == null || id != updatedPet.Id)
            {
                return BadRequest("Pet data is invalid or ID mismatch.");
            }

            var existingPet = await _petService.GetPetByIdAsync(id);
            if (existingPet == null)
            {
                _logger.LogWarning($"Pet with ID {id} not found for update.");
                return NotFound();
            }

            await _petService.UpdatePetAsync(updatedPet);
            _logger.LogInformation($"Updated pet with ID {id}.");
            return NoContent();
        }

        /// <summary>
        /// Elimina una mascota por su ID.
        /// </summary>
        /// <param name="id">El ID de la mascota a eliminar.</param>
        /// <returns>NoContent si la eliminación es exitosa, NotFound si la mascota no existe.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _petService.DeletePetAsync(id);
            if (!result)
            {
                _logger.LogWarning($"Pet with ID {id} not found for deletion.");
                return NotFound();
            }

            _logger.LogInformation($"Deleted pet with ID {id}.");
            return NoContent();
        }
    }
}
