
using System;

public class Product : IDisposable
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }

    private bool disposed = false;

    public Product(int id, string name)
    {
        ProductId = id;
        ProductName = name;
        Console.WriteLine($"Product {ProductName} created.");
    }

    // Deterministic cleanup
    public void Dispose()
    {
        if (!disposed)
        {
            Console.WriteLine($"Dispose called for Product: {ProductName}" );
            disposed = true;
        }
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Application started.");
        Product p1 = new Product(101, "Laptop");
        Console.WriteLine("Working with product...");

        // Explicitly release resources
        p1.Dispose();

        Console.WriteLine("Product disposed.");
        Console.WriteLine("Application completed.");
        Console.ReadLine();
    }
}
