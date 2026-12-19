using database_connectivity.Models;
using MySql.Data.MySqlClient;

namespace database_connectivity.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Initialize()
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS users (
                id INT AUTO_INCREMENT PRIMARY KEY,
                name VARCHAR(255) NOT NULL,
                email VARCHAR(255) NOT NULL
            )
            """;

        using var connection = new MySqlConnection(_connectionString);
        using var command = new MySqlCommand(sql, connection);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public IReadOnlyList<User> GetAll()
    {
        const string sql = "SELECT id, name, email FROM users ORDER BY id";
        var users = new List<User>();

        using var connection = new MySqlConnection(_connectionString);
        using var command = new MySqlCommand(sql, connection);
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new User
            {
                Id = reader.GetInt32("id"),
                Name = reader.GetString("name"),
                Email = reader.GetString("email")
            });
        }

        return users;
    }

    public bool Add(User user)
    {
        const string sql = "INSERT INTO users (name, email) VALUES (@name, @email)";

        using var connection = new MySqlConnection(_connectionString);
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@name", user.Name);
        command.Parameters.AddWithValue("@email", user.Email);
        connection.Open();

        return command.ExecuteNonQuery() == 1;
    }

    public bool Update(User user)
    {
        const string sql = "UPDATE users SET name = @name, email = @email WHERE id = @id";

        using var connection = new MySqlConnection(_connectionString);
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", user.Id);
        command.Parameters.AddWithValue("@name", user.Name);
        command.Parameters.AddWithValue("@email", user.Email);
        connection.Open();

        return command.ExecuteNonQuery() == 1;
    }

    public bool Delete(int id)
    {
        const string sql = "DELETE FROM users WHERE id = @id";

        using var connection = new MySqlConnection(_connectionString);
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        connection.Open();

        return command.ExecuteNonQuery() == 1;
    }
}
