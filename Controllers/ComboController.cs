using Microsoft.AspNetCore.Mvc;
using RestauranteAPI.Dtos;
using RestauranteAPI.Models;
using RestauranteAPI.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestauranteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComboController : ControllerBase
    {
        private readonly IComboService _comboService;

        public ComboController(IComboService comboService)
        {
            _comboService = comboService;
        }
        
        [HttpPost]
        public async Task<ActionResult<Combo>> CreateCombo([FromBody] ComboCreateDto comboDto)
        {
            try
            {
                var nuevoCombo = await _comboService.AddAsync(comboDto);

                return CreatedAtAction(nameof(GetCombo), new { id = nuevoCombo.Id }, nuevoCombo);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<Combo>>> GetCombos()
        {
            var combos = await _comboService.GetAllAsync();
            return Ok(combos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Combo>> GetCombo(int id)
        {
            var combo = await _comboService.GetByIdAsync(id);
            if (combo == null)
            {
                return NotFound();
            }
            return Ok(combo);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCombo(int id, Combo updatedCombo)
        {
            var existingCombo = await _comboService.GetByIdAsync(id);
            if (existingCombo == null)
            {
                return NotFound();
            }

            existingCombo.PlatoPrincipal = updatedCombo.PlatoPrincipal;
            existingCombo.Bebida = updatedCombo.Bebida;
            existingCombo.Entrante = updatedCombo.Entrante;
            existingCombo.Postre = updatedCombo.Postre;

            await _comboService.UpdateAsync(existingCombo);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCombo(int id)
        {
            var combo = await _comboService.GetByIdAsync(id);
            if (combo == null)
            {
                return NotFound();
            }
            await _comboService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("inicializar")]
        public async Task<IActionResult> InicializarDatos()
        {
            await _comboService.InicializarDatosAsync();
            return Ok("Datos inicializados correctamente.");
        }
    }
}