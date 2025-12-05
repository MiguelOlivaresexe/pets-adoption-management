using System.Collections.Generic;
using System.Threading.Tasks;

namespace pets_system.Services
{
    public interface IOwnerService
    {
        Task<IEnumerable<Owner>> GetAllOwnersAsync();
        Task<Owner> GetOwnerByIdAsync(int id);
        Task<Owner> AddOwnerAsync(Owner owner);
        Task<Owner> UpdateOwnerAsync(Owner owner);
        Task<bool> DeleteOwnerAsync(int id);
    }
}
