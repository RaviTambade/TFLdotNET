
using System;
using System.Collections.Generic;

// Entity class
public class Player : IComparable<Player>
{
    public string Name { get; set; }
    public int Runs { get; set; }

    // Default sorting: By Runs
    public int CompareTo(Player? other)
    {
        if (other == null)
            return 1;

        return Runs.CompareTo(other.Runs);
    }
}

// Custom comparer: By Player Name
class PlayerNameComparer : IComparer<Player>
{
    public int Compare(Player? x, Player? y)
    {
        return string.Compare(
            x?.Name,
            y?.Name,
            StringComparison.Ordinal
        );
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create players
        List<Player> players = new List<Player>
        {
            new Player { Name = "Virat", Runs = 85 },
            new Player { Name = "Rohit", Runs = 45 },
            new Player { Name = "Dhoni", Runs = 70 },
            new Player { Name = "Sachin", Runs = 100 },
            new Player { Name = "Rahul", Runs = 55 }
        };

        // Display original list
        Console.WriteLine("Original Players:");

        foreach (Player p in players)
        {
            Console.WriteLine($"{p.Name} - {p.Runs}");
        }

        // Sorting using IComparable
        players.Sort();

        Console.WriteLine("\nSorted By Runs:");

        foreach (Player p in players)
        {
            Console.WriteLine($"{p.Name} - {p.Runs}");
        }

        // Sorting using IComparer
        players.Sort(new PlayerNameComparer());

        Console.WriteLine("\nSorted By Name:");

        foreach (Player p in players)
        {
            Console.WriteLine($"{p.Name} - {p.Runs}");
        }
    }
}
