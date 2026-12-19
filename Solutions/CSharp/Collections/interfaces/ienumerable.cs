
using System;
using System.Collections;
using System.Collections.Generic;

// Step 1: Player Entity
public class Player
{
    public string Name { get; set; }
    public int Runs { get; set; }
}

// Step 2: Team Collection
public class Team : IEnumerable<Player>
{
    private Player[] players =
    {
        new Player { Name = "Sachin", Runs = 40000 },
        new Player { Name = "Rahul", Runs = 35000 },
        new Player { Name = "Mahendra", Runs = 34000 }
    };

    // Generic Enumerator
    public IEnumerator<Player> GetEnumerator()
    {
        return ((IEnumerable<Player>)players).GetEnumerator();
    }

    // Non-generic Enumerator
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

// Step 3: Main Program
class Program
{
    static void Main(string[] args)
    {
        // Create Team object
        Team team = new Team();

        Console.WriteLine("Indian Cricket Team Players");
        Console.WriteLine("----------------------------");

        // Iterate using foreach
        foreach (Player player in team)
        {
            Console.WriteLine($"Name: {player.Name}, Runs: {player.Runs}"
            );
        }
    }
}
