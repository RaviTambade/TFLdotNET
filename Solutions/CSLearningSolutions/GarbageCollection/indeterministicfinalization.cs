
using System;

public class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }

    public Product(int id, string name)
    {
        ProductId = id;
        ProductName = name;
        Console.WriteLine($"Product {ProductName} created.");
    }

    // Finalizer
    ~Product()
    {
        Console.WriteLine($"Finalizer called for Product: {ProductName}" );
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Application started.");

        Product p1 = new Product(101, "Laptop");
        Product p2 = new Product(102, "Mobile");

        Console.WriteLine("Products created.");

        // Remove object references
        p1 = null;
        p2 = null;

        Console.WriteLine("References removed.");
        Console.WriteLine("Main method completed.");

        // Request Garbage Collection
        GC.Collect();

        // Wait for pending finalizers
        GC.WaitForPendingFinalizers();
        Console.WriteLine("Garbage collection completed.");
        Console.ReadLine();
    }
}
