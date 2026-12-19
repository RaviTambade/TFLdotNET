using database_connectivity.Models;
using database_connectivity.Repositories;
using MySql.Data.MySqlClient;

namespace database_connectivity.UI;

public sealed class UIManager
{
    private readonly IUserRepository _userRepository;

    public UIManager(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void Run()
    {
        var running = true;

        while (running)
        {
            ShowMenu();
            Console.Write("Select an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    ExecuteDatabaseOperation(ListUsers);
                    break;
                case "2":
                    ExecuteDatabaseOperation(AddUser);
                    break;
                case "3":
                    ExecuteDatabaseOperation(UpdateUser);
                    break;
                case "4":
                    ExecuteDatabaseOperation(DeleteUser);
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Choose 0 through 4.");
                    break;
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("User management");
        Console.WriteLine("1. List users");
        Console.WriteLine("2. Add user");
        Console.WriteLine("3. Update user");
        Console.WriteLine("4. Delete user");
        Console.WriteLine("0. Exit");
    }

    private void ExecuteDatabaseOperation(Action operation)
    {
        try
        {
            operation();
        }
        catch (MySqlException exception)
        {
            Console.WriteLine($"Database operation failed: {exception.Message}");
        }
    }

    private void ListUsers()
    {
        var users = _userRepository.GetAll();
        if (users.Count == 0)
        {
            Console.WriteLine("No users found.");
            return;
        }

        foreach (var user in users)
        {
            Console.WriteLine($"ID: {user.Id}, Name: {user.Name}, Email: {user.Email}");
        }
    }

    private void AddUser()
    {
        var user = new User
        {
            Name = ReadRequiredValue("Name: "),
            Email = ReadRequiredValue("Email: ")
        };

        Console.WriteLine(_userRepository.Add(user) ? "User added." : "User was not added.");
    }

    private void UpdateUser()
    {
        var user = new User
        {
            Id = ReadId(),
            Name = ReadRequiredValue("New name: "),
            Email = ReadRequiredValue("New email: ")
        };

        Console.WriteLine(_userRepository.Update(user)
            ? "User updated."
            : $"No user found with ID {user.Id}.");
    }

    private void DeleteUser()
    {
        var id = ReadId();
        Console.WriteLine(_userRepository.Delete(id)
            ? "User deleted."
            : $"No user found with ID {id}.");
    }

    private static int ReadId()
    {
        while (true)
        {
            Console.Write("User ID: ");
            if (int.TryParse(Console.ReadLine(), out var id) && id > 0)
            {
                return id;
            }

            Console.WriteLine("Enter a positive numeric ID.");
        }
    }

    private static string ReadRequiredValue(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("A value is required.");
        }
    }
}
