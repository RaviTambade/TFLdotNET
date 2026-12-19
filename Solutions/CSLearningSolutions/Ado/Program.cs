using database_connectivity.Repositories;
using database_connectivity.UI;

internal static class Program
{
    private static void Main()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING")
            ?? "Server=localhost;Port=3306;Database=product_db;User=root;Password=Root123;";

        var userRepository = new UserRepository(connectionString);
        userRepository.Initialize();

        var uiManager = new UIManager(userRepository);
        uiManager.Run();
    }
}
