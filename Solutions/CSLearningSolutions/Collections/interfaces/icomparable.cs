using System;
using System.Collections.Generic;

public class Player : IComparable<Player>
{
    public string Name { get; set; }

    public int Runs { get; set; }

    // Define comparison logic
    public int CompareTo(Player? other)
    {
        if (other == null)
            return 1;

        return Runs.CompareTo(other.Runs);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Create a List of Players
        List<Player> players = new List<Player>
        {
            new Player { Name = "Virat", Runs = 85 },
            new Player { Name = "Rohit", Runs = 45 },
            new Player { Name = "Dhoni", Runs = 70 },
            new Player { Name = "Sachin", Runs = 100 },
            new Player { Name = "Rahul", Runs = 55 }
        };

        // Step 2: Display original players
        Console.WriteLine("Original Player List:");

        foreach (Player player in players)
        {
            Console.WriteLine(player.Name + " - " + player.Runs);
        }

        // Step 3: Sort players using IComparable
        players.Sort();

        // Step 4: Display sorted players
        Console.WriteLine("\nPlayers Sorted By Runs:");

        foreach (Player player in players)
        {
            Console.WriteLine(player.Name + " - " + player.Runs);
        }
    }
}
