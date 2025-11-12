namespace RestauranteAPI.Services
{
    public interface IEntranteService
    {
        Task<List<Entrante>> GetAllAsync();
        Task<Entrante?> GetByIdAsync(int id);
        Task AddAsync(Entrante entrante);
        Task UpdateAsync(Entrante entrante);
        Task DeleteAsync(int id);
        Task InicializarDatosAsync();

    }
}
