using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace pets_system.Services
{
    public class VeterinarianService : IVeterinarianService
    {
        private readonly ApplicationDbContext _context;

        public VeterinarianService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Veterinarian>> GetAllVeterinariansAsync()
        {
            return await _context.Veterinarians.ToListAsync();
        }

        public async Task<Veterinarian> GetVeterinarianByIdAsync(int id)
        {
            return await _context.Veterinarians.FindAsync(id);
        }

        public async Task<Veterinarian> AddVeterinarianAsync(Veterinarian veterinarian)
        {
            _context.Veterinarians.Add(veterinarian);
            await _context.SaveChangesAsync();
            return veterinarian;
        }

        public async Task<Veterinarian> UpdateVeterinarianAsync(Veterinarian veterinarian)
        {
            _context.Entry(veterinarian).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return veterinarian;
        }

        public async Task<bool> DeleteVeterinarianAsync(int id)
        {
            var veterinarian = await _context.Veterinarians.FindAsync(id);
            if (veterinarian == null)
            {
                return false;
            }

            _context.Veterinarians.Remove(veterinarian);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
