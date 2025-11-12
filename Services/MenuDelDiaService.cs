using RestauranteAPI.Dtos;
using RestauranteAPI.Models;
using RestauranteAPI.Repositories; 
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestauranteAPI.Services
{
    public class MenuDelDiaService : IMenuDelDiaService
    {
        private readonly IMenuDelDiaRepository _menuRepository;

        private readonly IPlatoPrincipalRepository _platoRepo;
        private readonly IBebidaRepository _bebidaRepo;
        private readonly IPostreRepository _postreRepo;

        public MenuDelDiaService(
            IMenuDelDiaRepository menuRepository, 
            IPlatoPrincipalRepository platoRepo, 
            IBebidaRepository bebidaRepo, 
            IPostreRepository postreRepo)
        {
            _menuRepository = menuRepository;
            _platoRepo = platoRepo;
            _bebidaRepo = bebidaRepo;
            _postreRepo = postreRepo;
        }

        public async Task<MenuDelDia> CreateMenuAsync(MenuDelDiaCreateDto createDto)
        {

            var menuExistente = await _menuRepository.GetByDateAsync(createDto.Fecha);
            if (menuExistente != null)
            {
                throw new InvalidOperationException("Ya existe un menú para esta fecha.");
            }

            var plato = await _platoRepo.GetByIdAsync(createDto.PlatoPrincipalId);
            var bebida = await _bebidaRepo.GetByIdAsync(createDto.BebidaId);
            var postre = await _postreRepo.GetByIdAsync(createDto.PostreId);

            if (plato == null || bebida == null || postre == null)
            {
                throw new KeyNotFoundException("Uno o más productos no fueron encontrados.");
            }

            double precioTotal = plato.Precio + bebida.Precio + postre.Precio;
            
            var nuevoMenu = new MenuDelDia
            {
                Fecha = createDto.Fecha.Date,
                PrecioTotal = precioTotal, 
                PlatoPrincipal = plato,
                Bebida = bebida,
                Postre = postre
            };
            return await _menuRepository.AddAsync(nuevoMenu);
        }

        
        public async Task<MenuDelDia> GetMenuByIdAsync(int id)
        {
            return await _menuRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<MenuDelDia>> GetAllMenusAsync()
        {
            return await _menuRepository.GetAllAsync();
        }

        public async Task<MenuDelDia> GetMenuByDateAsync(DateTime fecha)
        {
            return await _menuRepository.GetByDateAsync(fecha);
        }
    }
}