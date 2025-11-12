using RestauranteAPI.Dtos; 
using RestauranteAPI.Models; 

namespace RestauranteAPI.Services
{
    public interface IComboService
    {
        Task<List<Combo>> GetAllAsync();
        Task<Combo?> GetByIdAsync(int id);
        
        Task<Combo> AddAsync(ComboCreateDto dto);

        Task UpdateAsync(Combo combo); 
        Task DeleteAsync(int id);
        Task InicializarDatosAsync();
    }
}