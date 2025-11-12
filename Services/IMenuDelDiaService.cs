using RestauranteAPI.Dtos; 
using RestauranteAPI.Models; 
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestauranteAPI.Services
{
    public interface IMenuDelDiaService
    {
        Task<MenuDelDia> CreateMenuAsync(MenuDelDiaCreateDto createDto);
        
        Task<MenuDelDia> GetMenuByIdAsync(int id);
        Task<IEnumerable<MenuDelDia>> GetAllMenusAsync();
        Task<MenuDelDia> GetMenuByDateAsync(DateTime fecha);
    }
}