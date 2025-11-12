using Microsoft.AspNetCore.Mvc;
using RestauranteAPI.Dtos; 
using RestauranteAPI.Models;
using RestauranteAPI.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks; // el servidor puede atender otras peticiones mientras espera a que se complete la operacion asincrona

namespace RestauranteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuDelDiaController : ControllerBase
    {
        private readonly IMenuDelDiaService _menuService;

        public MenuDelDiaController(IMenuDelDiaService menuService)
        {
            _menuService = menuService;
        }

        // QueryParamsMenuDelDia es la abreviación de los datos mediante el nombre de la clase
        // si quisiera usar una api_key para autentificar el cliente sería aqui abajo

        [HttpPost]
       
       public async Task<ActionResult<MenuDelDia>> CreateMenu([FromQuery] QueryParamsMenuDelDia queryParamsMenuDelDia, [FromBody] MenuDelDiaCreateDto createDto)
        {
            try
            {
                var nuevoMenu1 = queryParamsMenuDelDia;
                var nuevoMenu = await _menuService.CreateMenuAsync(createDto);
                
                return CreatedAtAction(nameof(GetMenuById), new { id = nuevoMenu.Id }, nuevoMenu);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message); 
            }
            catch (InvalidOperationException ex)
            {

                return Conflict(ex.Message); 
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuDelDia>>> GetAllMenus()
        {
            var menus = await _menuService.GetAllMenusAsync();
            return Ok(menus);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MenuDelDia>> GetMenuById(int id)
        {
            var menu = await _menuService.GetMenuByIdAsync(id);
            if (menu == null)
            {
                return NotFound("No se encontró menú con ese ID.");
            }
            return Ok(menu);
        }

        [HttpGet("fecha/{fecha}")]
        public async Task<ActionResult<MenuDelDia>> GetMenuByDate(string fecha)
        {
            if (!DateTime.TryParse(fecha, out DateTime fechaValida))
            {
                return BadRequest("Formato de fecha inválido. Use yyyy-MM-dd.");
            }
            
            var menu = await _menuService.GetMenuByDateAsync(fechaValida);
            if (menu == null)
            {
                return NotFound("No se encontró menú para esa fecha.");
            }
            return Ok(menu);
        }
    }
}