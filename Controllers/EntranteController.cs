using Microsoft.AspNetCore.Mvc;
using RestauranteAPI.Services;

namespace RestauranteAPI.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class EntranteController : ControllerBase
   {
    private static List<Entrante> platos = new List<Entrante>();

    private readonly IEntranteService _entranteService;

    public EntranteController(IEntranteService entranteService)
        {
            _entranteService = entranteService;
        }
    
        [HttpGet]
        public async Task<ActionResult<List<Entrante>>> GetEntrante()
        {
            var entrantes = await _entranteService.GetAllAsync();
            return Ok(entrantes);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Entrante>> GetEntrante(int id)
        {
            var entrante = await _entranteService.GetByIdAsync(id);
            if (entrante == null)
            {
                return NotFound();
            }
            return Ok(entrante);
        }

        [HttpPost]
        public async Task<ActionResult<Entrante>> CreateEntrante(Entrante entrante)
        {
            await _entranteService.AddAsync(entrante);
            return CreatedAtAction(nameof(GetEntrante), new { id = entrante.Id }, entrante);
        }

       [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEntrante(int id, Entrante updatedEntrante)
        {
            var existingEntrante = await _entranteService.GetByIdAsync(id);
            if (existingEntrante == null)
            {
                return NotFound();
            }

            // Actualizar el plato existente
            existingEntrante.Nombre = updatedEntrante.Nombre;
            existingEntrante.Precio = updatedEntrante.Precio;
            existingEntrante.Ingredientes = updatedEntrante.Ingredientes;

            await _entranteService.UpdateAsync(existingEntrante);
            return NoContent();
        }
  
       [HttpDelete("{id}")]
       public async Task<IActionResult> DeleteEntrante(int id)
       {
           var entrante = await _entranteService.GetByIdAsync(id);
           if (entrante == null)
           {
               return NotFound();
           }
           await _entranteService.DeleteAsync(id);
           return NoContent();
       }

        [HttpPost("inicializar")]
        public async Task<IActionResult> InicializarDatos()
        {
            await _entranteService.InicializarDatosAsync();
            return Ok("Datos inicializados correctamente.");
        }

   }
}