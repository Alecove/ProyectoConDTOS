using Microsoft.Data.SqlClient;
using Models; 
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestauranteAPI.Repositories
{
    public class ComboRepository : IComboRepository
    {
        private readonly string _connectionString;

        public ComboRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("RestauranteDB") ?? "Not found";
        }

        private const string ComboSelectQuery = @"
            SELECT 
                c.Id, c.Nombre, c.PrecioTotal, 
                p.Id AS PlatoId, p.Nombre AS PlatoNombre, p.Precio AS PlatoPrecio, p.Ingredientes AS PlatoIngredientes,
                b.Id AS BebidaId, b.Nombre AS BebidaNombre, b.Precio AS BebidaPrecio, b.EsAlcoholica,
                e.Id AS EntranteId, e.Nombre AS EntranteNombre, e.Precio AS EntrantePrecio, e.Ingredientes AS EntranteIngredientes,
                po.Id AS PostreId, po.Nombre AS PostreNombre, po.Precio AS PostrePrecio, po.Calorias
            FROM 
                Combo AS c
            INNER JOIN 
                PlatoPrincipal AS p ON c.PlatoPrincipalId = p.Id
            INNER JOIN 
                Bebida AS b ON c.BebidaId = b.Id
            INNER JOIN
                Entrante AS e ON c.EntranteId = e.Id
            INNER JOIN 
                Postre AS po ON c.PostreId = po.Id";
        
        private Combo MapReaderToCombo(SqlDataReader reader)
        {
            var combo = new Combo
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                Precio = (double)reader.GetDecimal(reader.GetOrdinal("PrecioTotal")),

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
                Entrante = new Entrante
                {
                    Id = reader.GetInt32(reader.GetOrdinal("EntranteId")),
                    Nombre = reader.GetString(reader.GetOrdinal("EntranteNombre")),
                    Precio = (double)reader.GetDecimal(reader.GetOrdinal("EntrantePrecio")),
                    Ingredientes = reader.GetString(reader.GetOrdinal("EntranteIngredientes"))
                },
                Postre = new Postre
                {
                    Id = reader.GetInt32(reader.GetOrdinal("PostreId")),
                    Nombre = reader.GetString(reader.GetOrdinal("PostreNombre")),
                    Precio = (double)reader.GetDecimal(reader.GetOrdinal("PostrePrecio")),
                    Calorias = reader.GetInt32(reader.GetOrdinal("Calorias"))
                }
            };
            
            return combo;
        }

        public async Task<List<Combo>> GetAllAsync()
        {
            var combos = new List<Combo>();
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(ComboSelectQuery, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        combos.Add(MapReaderToCombo(reader));
                    }
                }
            }
            return combos;
        }

        public async Task<Combo> GetByIdAsync(int id)
        {
            Combo combo = null;
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = $"{ComboSelectQuery} WHERE c.Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            combo = MapReaderToCombo(reader);
                        }
                    }
                }
            }
            return combo;
        }

        public async Task AddAsync(Combo combo)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"INSERT INTO Combo (Nombre, PrecioTotal, PlatoPrincipalId, BebidaId, EntranteId, PostreId) 
                                 VALUES (@Nombre, @PrecioTotal, @PlatoId, @BebidaId, @EntranteId, @PostreId)";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nombre", combo.Nombre);
                    command.Parameters.AddWithValue("@PrecioTotal", combo.Precio);
                    command.Parameters.AddWithValue("@PlatoId", combo.PlatoPrincipal.Id);
                    command.Parameters.AddWithValue("@BebidaId", combo.Bebida.Id);
                    command.Parameters.AddWithValue("@EntranteId", combo.Entrante.Id);
                    command.Parameters.AddWithValue("@PostreId", combo.Postre.Id);
                    
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task UpdateAsync(Combo combo)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"UPDATE Combo SET 
                                    Nombre = @Nombre,
                                    PrecioTotal = @PrecioTotal,
                                    PlatoPrincipalId = @PlatoId, 
                                    BebidaId = @BebidaId, 
                                    EntranteId = @EntranteId, 
                                    PostreId = @PostreId
                                 WHERE Id = @Id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", combo.Id);
                    command.Parameters.AddWithValue("@Nombre", combo.Nombre);
                    command.Parameters.AddWithValue("@PrecioTotal", combo.Precio);
                    command.Parameters.AddWithValue("@PlatoId", combo.PlatoPrincipal.Id);
                    command.Parameters.AddWithValue("@BebidaId", combo.Bebida.Id);
                    command.Parameters.AddWithValue("@EntranteId", combo.Entrante.Id);
                    command.Parameters.AddWithValue("@PostreId", combo.Postre.Id);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM Combo WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}