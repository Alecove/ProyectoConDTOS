using Microsoft.Data.SqlClient;
using RestauranteAPI.Models; 
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestauranteAPI.Repositories
{
    public class MenuDelDiaRepository : IMenuDelDiaRepository
    {
        private readonly string _connectionString;

        public MenuDelDiaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("RestauranteDB") ?? "Not found";
        }


        public async Task<MenuDelDia> AddAsync(MenuDelDia menu)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO MenuDelDia (Fecha, PlatoPrincipalId, BebidaId, PostreId, PrecioTotal) 
                    VALUES (@Fecha, @PlatoPrincipalId, @BebidaId, @PostreId, @PrecioTotal);
                    
                    SELECT SCOPE_IDENTITY();";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Fecha", menu.Fecha);
                    command.Parameters.AddWithValue("@PrecioTotal", menu.PrecioTotal);

                    command.Parameters.AddWithValue("@PlatoPrincipalId", menu.PlatoPrincipal.Id);
                    command.Parameters.AddWithValue("@BebidaId", menu.Bebida.Id);
                    command.Parameters.AddWithValue("@PostreId", menu.Postre.Id);

                    var newId = await command.ExecuteScalarAsync();
                    menu.Id = Convert.ToInt32(newId);
                }
            }
            return menu;
        }

        // Query base con JOINs para reutilizar y así evitar repetir código
        private const string MenuDelDiaSelectQuery = @"
            SELECT 
                m.Id, m.Fecha, m.PrecioTotal,
                p.Id AS PlatoId, p.Nombre AS PlatoNombre, p.Precio AS PlatoPrecio, p.Ingredientes AS PlatoIngredientes,
                b.Id AS BebidaId, b.Nombre AS BebidaNombre, b.Precio AS BebidaPrecio, b.EsAlcoholica,
                po.Id AS PostreId, po.Nombre AS PostreNombre, po.Precio AS PostrePrecio, po.Calorias
            FROM 
                MenuDelDia AS m
            INNER JOIN 
                PlatoPrincipal AS p ON m.PlatoPrincipalId = p.Id
            INNER JOIN 
                Bebida AS b ON m.BebidaId = b.Id
            INNER JOIN 
                Postre AS po ON m.PostreId = po.Id";


        public async Task<IEnumerable<MenuDelDia>> GetAllAsync()
        {
            var menus = new List<MenuDelDia>();
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = MenuDelDiaSelectQuery; 

                using (var command = new SqlCommand(query, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        menus.Add(MapReaderToMenu(reader));
                    }
                }
            }
            return menus;
        }

        public async Task<MenuDelDia> GetByIdAsync(int id)
        {
            MenuDelDia menu = null;
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = $"{MenuDelDiaSelectQuery} WHERE m.Id = @Id"; 

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            menu = MapReaderToMenu(reader);
                        }
                    }
                }
            }
            return menu;
        }

        public async Task<MenuDelDia> GetByDateAsync(DateTime fecha)
        {
            MenuDelDia menu = null;
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = $"{MenuDelDiaSelectQuery} WHERE CONVERT(date, m.Fecha) = @Fecha";

                using (var command = new SqlCommand(query, connection))
                {
                    // Pasamos solo la fecha
                    command.Parameters.AddWithValue("@Fecha", fecha.Date); 
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            menu = MapReaderToMenu(reader);
                        }
                    }
                }
            }
            return menu;
        }


        private MenuDelDia MapReaderToMenu(SqlDataReader reader)
        {
            return new MenuDelDia
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                PrecioTotal = (double)reader.GetDecimal(reader.GetOrdinal("PrecioTotal")),

                PlatoPrincipal = new PlatoPrincipal
                {
                    Id = reader.GetInt32(reader.GetOrdinal("PlatoId")),
                    Nombre = reader.GetString(reader.GetOrdinal("PlatoNombre")),
                    Precio = (double)reader.GetDecimal(reader.GetOrdinal("PlatoPrecio")),
                    Ingredientes = reader.GetString(reader.GetOrdinal("PlatoIngredientes"))
                },

                Bebida = new Bebida
                {
                    Id = reader.GetInt32(reader.GetOrdinal("BebidaId")),
                    Nombre = reader.GetString(reader.GetOrdinal("BebidaNombre")),
                    Precio = (double)reader.GetDecimal(reader.GetOrdinal("BebidaPrecio")),
                    EsAlcoholica = reader.GetBoolean(reader.GetOrdinal("EsAlcoholica"))
                },

                Postre = new Postre
                {
                    Id = reader.GetInt32(reader.GetOrdinal("PostreId")),
                    Nombre = reader.GetString(reader.GetOrdinal("PostreNombre")),
                    Precio = (double)reader.GetDecimal(reader.GetOrdinal("PostrePrecio")),
                    Calorias = reader.GetInt32(reader.GetOrdinal("Calorias"))
                }
            };
        }
    }
}