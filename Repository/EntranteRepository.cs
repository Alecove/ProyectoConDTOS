using Microsoft.Data.SqlClient;

using RestauranteAPI.Repositories;


namespace RestauranteAPI.Repositories
{
    public  class EntranteRepository : IEntranteRepository
    {
        private readonly String _connectionString;
    

    public EntranteRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("RestauranteDB") ?? "Not found";
    }

    public async Task<List<Entrante>> GetAllAsync()
    {
        var entrantes = new List<Entrante>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "SELECT Id, Nombre, Precio, Ingredientes FROM Entrante";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var entrante = new Entrante
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Precio = (double)reader.GetDecimal(2),
                            Ingredientes = reader.GetString(3)
                        }; 

                        entrantes.Add(entrante);
                    }
                }
            }
        }
        return entrantes;
    }

    public async Task<Entrante> GetByIdAsync(int id)
    {
        Entrante entrante = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "SELECT Id, Nombre, Precio, Ingredientes, Id FROM Entrante WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        entrante = new Entrante
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Precio = Convert.ToDouble(reader.GetDecimal(2)), 
                            Ingredientes = reader.GetString(3)
                            
                        };
                    }
                }
            }
        }
        return entrante;
    }

    public async Task AddAsync(Entrante entrante)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "INSERT INTO Entrante (Nombre, Precio, Ingredientes) VALUES (@Nombre, @Precio, @Ingredientes)";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Nombre", entrante.Nombre);
                command.Parameters.AddWithValue("@Precio", entrante.Precio);
                command.Parameters.AddWithValue("@Ingredientes", entrante.Ingredientes);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task UpdateAsync(Entrante entrante)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "UPDATE Productos SET Nombre = @Nombre, Precio = @Precio, Ingredientes = @Ingredientes WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", entrante.Id);
                command.Parameters.AddWithValue("@Nombre", entrante.Nombre);
                command.Parameters.AddWithValue("@Precio", entrante.Precio);
                command.Parameters.AddWithValue("@Ingredientes", entrante.Ingredientes);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "DELETE FROM Entrante WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task InicializarDatosAsync()
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Comando SQL para insertar datos iniciales
            var query = @"
                INSERT INTO Entrante (Nombre, Precio, Ingredientes)
                VALUES 
                (@Nombre1, @Precio1, @Ingredientes1),
                (@Nombre2, @Precio2, @Ingredientes2)";

            using (var command = new SqlCommand(query, connection))
            {
                // Parámetros para el primer plato
                command.Parameters.AddWithValue("@Nombre1", "Nachos con");
                command.Parameters.AddWithValue("@Precio1", 12.50);
                command.Parameters.AddWithValue("@Ingredientes1", "nachos, queso");

                // Parámetros para el segundo plato
                command.Parameters.AddWithValue("@Nombre2", "Aros de Cebolla");
                command.Parameters.AddWithValue("@Precio2", 10.00);
                command.Parameters.AddWithValue("@Ingredientes2", "aros, cebolla");

                await command.ExecuteNonQueryAsync();
            }
        }
    }
    }
}