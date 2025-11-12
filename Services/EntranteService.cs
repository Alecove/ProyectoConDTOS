using RestauranteAPI.Repositories;

namespace RestauranteAPI.Services
{
    public class EntranteService : IEntranteService
    {
        private readonly IEntranteRepository _entranteRepository;

        public EntranteService(IEntranteRepository entranteRepository)
        {
            _entranteRepository = entranteRepository;
            
        }

        public async Task<List<Entrante>> GetAllAsync()
        {
            return await _entranteRepository.GetAllAsync();
        }

        public async Task<Entrante?> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor que cero.");

            return await _entranteRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Entrante entrante)
        {
            if (string.IsNullOrWhiteSpace(entrante.Nombre))
                throw new ArgumentException("El nombre del entrante no puede estar vacío.");

            if (entrante.Precio <= 0)
                throw new ArgumentException("El precio debe ser mayor que cero.");

            await _entranteRepository.AddAsync(entrante);
        }

        public async Task UpdateAsync(Entrante entrante)
        {
            if (entrante.Id <= 0)
                throw new ArgumentException("El ID no es válido para actualización.");

            if (string.IsNullOrWhiteSpace(entrante.Nombre))
                throw new ArgumentException("El nombre del entrante no puede estar vacío.");

            await _entranteRepository.UpdateAsync(entrante);
        }

        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID no es válido para eliminación.");

            await _entranteRepository.DeleteAsync(id);
        }

        public async Task InicializarDatosAsync() {
            await _entranteRepository.InicializarDatosAsync();
        }
    }
}
