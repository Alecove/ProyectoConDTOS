using RestauranteAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestauranteAPI.Repositories
{
    public interface IMenuDelDiaRepository
    {
        Task<MenuDelDia> AddAsync(MenuDelDia menu);
        Task<MenuDelDia> GetByIdAsync(int id);
        Task<IEnumerable<MenuDelDia>> GetAllAsync();
        Task<MenuDelDia> GetByDateAsync(DateTime fecha);
    }
}