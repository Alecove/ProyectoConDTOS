using Models;

namespace RestauranteAPI.Repositories
{
    public interface IEntranteRepository
    {
        Task<List<Entrante>> GetAllAsync();
        Task<Entrante?> GetByIdAsync(int id);
        Task AddAsync(Entrante entrante);
        Task UpdateAsync(Entrante entrante);
        Task DeleteAsync(int id);
        Task InicializarDatosAsync();
    }
}
