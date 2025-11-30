using Microsoft.AspNetCore.Mvc;
using pets_system; // Importar el namespace donde se encuentra la clase Pet

namespace pets_system.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PetsController : ControllerBase
    {
        private static List<Pet> _pets = new List<Pet>
        {
            new Pet { Id = 1, Name = "Buddy", Species = "Dog", Breed = "Golden Retriever", DateOfBirth = new DateOnly(2019, 5, 10) },
            new Pet { Id = 2, Name = "Whiskers", Species = "Cat", Breed = "Siamese", DateOfBirth = new DateOnly(2020, 1, 15) }
        };
        private static int _nextId = 3;

        private readonly ILogger<PetsController> _logger;

        public PetsController(ILogger<PetsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IEnumerable<Pet> Get()
        {
            _logger.LogInformation("Getting all pets.");
            return _pets;
        }

        [HttpGet("{id}")]
        public ActionResult<Pet> Get(int id)
        {
            var pet = _pets.FirstOrDefault(p => p.Id == id);
            if (pet == null)
            {
                _logger.LogWarning($"Pet with ID {id} not found.");
                return NotFound();
            }
            _logger.LogInformation($"Getting pet with ID {id}.");
            return pet;
        }

        [HttpPost]
        public ActionResult<Pet> Post([FromBody] Pet newPet)
        {
            if (newPet == null)
            {
                return BadRequest("Pet data is null.");
            }

            newPet.Id = _nextId++;
            _pets.Add(newPet);
            _logger.LogInformation($"Created new pet with ID {newPet.Id}.");
            return CreatedAtAction(nameof(Get), new { id = newPet.Id }, newPet);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Pet updatedPet)
        {
            if (updatedPet == null || id != updatedPet.Id)
            {
                return BadRequest("Pet data is invalid or ID mismatch.");
            }

            var existingPet = _pets.FirstOrDefault(p => p.Id == id);
            if (existingPet == null)
            {
                _logger.LogWarning($"Pet with ID {id} not found for update.");
                return NotFound();
            }

            existingPet.Name = updatedPet.Name;
            existingPet.Species = updatedPet.Species;
            existingPet.Breed = updatedPet.Breed;
            existingPet.DateOfBirth = updatedPet.DateOfBirth;
            _logger.LogInformation($"Updated pet with ID {id}.");
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var petToRemove = _pets.FirstOrDefault(p => p.Id == id);
            if (petToRemove == null)
            {
                _logger.LogWarning($"Pet with ID {id} not found for deletion.");
                return NotFound();
            }

            _pets.Remove(petToRemove);
            _logger.LogInformation($"Deleted pet with ID {id}.");
            return NoContent();
        }
    }
}
