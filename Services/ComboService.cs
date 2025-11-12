using RestauranteAPI.Dtos;
using RestauranteAPI.Models;
using RestauranteAPI.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestauranteAPI.Services
{
    public class ComboService : IComboService
    {
        private readonly IComboRepository _comboRepository;
        
        private readonly IPlatoPrincipalRepository _platoRepo;
        private readonly IBebidaRepository _bebidaRepo;
        private readonly IEntranteRepository _entranteRepo;
        private readonly IPostreRepository _postreRepo;

        public ComboService(
            IComboRepository comboRepository,
            IPlatoPrincipalRepository platoRepo,
            IBebidaRepository bebidaRepo,
            IEntranteRepository entranteRepo,
            IPostreRepository postreRepo)
        {
            _comboRepository = comboRepository;
            _platoRepo = platoRepo;
            _bebidaRepo = bebidaRepo;
            _entranteRepo = entranteRepo;
            _postreRepo = postreRepo;
        }

        public async Task<Combo> AddAsync(ComboCreateDto dto)
        {
            var plato = await _platoRepo.GetByIdAsync(dto.PlatoPrincipalId);
            var bebida = await _bebidaRepo.GetByIdAsync(dto.BebidaId);
            var entrante = await _entranteRepo.GetByIdAsync(dto.EntranteId);
            var postre = await _postreRepo.GetByIdAsync(dto.PostreId);


            if (plato == null || bebida == null || entrante == null || postre == null)
            {
                throw new KeyNotFoundException("Uno o más productos del combo no fueron encontrados.");
            }

            var nuevoCombo = new Combo(
                plato, 
                bebida, 
                entrante, 
                postre
            );

            if (!string.IsNullOrWhiteSpace(dto.Nombre))
            {
                nuevoCombo.Nombre = dto.Nombre;
            }

            await _comboRepository.AddAsync(nuevoCombo);
            return nuevoCombo;
        }


        public async Task<List<Combo>> GetAllAsync()
        {
            return await _comboRepository.GetAllAsync();
        }

        public async Task<Combo?> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor que cero.");

            return await _comboRepository.GetByIdAsync(id);
        }


        public async Task UpdateAsync(Combo combo)
        {
            if (combo.Id <= 0)
                throw new ArgumentException("El ID no es válido para actualización.");

            if (string.IsNullOrWhiteSpace(combo.Nombre))
                throw new ArgumentException("El nombre del combo no puede estar vacío.");

            await _comboRepository.UpdateAsync(combo);
        }

        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID no es válido para eliminación.");

            await _comboRepository.DeleteAsync(id);
        }

        public async Task InicializarDatosAsync()
        {
   
            var plato = await _platoRepo.GetByIdAsync(1);
            var bebida = await _bebidaRepo.GetByIdAsync(1);
            var entrante = await _entranteRepo.GetByIdAsync(1);
            var postre = await _postreRepo.GetByIdAsync(1);

            if (plato != null && bebida != null && entrante != null && postre != null)
            {
                var comboDto = new ComboCreateDto
                {
                    PlatoPrincipalId = plato.Id,
                    BebidaId = bebida.Id,
                    EntranteId = entrante.Id,
                    PostreId = postre.Id,
                    Nombre = "Combo Inicial"
                };
                
                await AddAsync(comboDto);
            }
        }
    }
}