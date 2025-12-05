using System.Collections.Generic;
using System.Threading.Tasks;

namespace pets_system.Services
{
    public interface IVeterinarianService
    {
        Task<IEnumerable<Veterinarian>> GetAllVeterinariansAsync();
        Task<Veterinarian> GetVeterinarianByIdAsync(int id);
        Task<Veterinarian> AddVeterinarianAsync(Veterinarian veterinarian);
        Task<Veterinarian> UpdateVeterinarianAsync(Veterinarian veterinarian);
        Task<bool> DeleteVeterinarianAsync(int id);
    }
}
