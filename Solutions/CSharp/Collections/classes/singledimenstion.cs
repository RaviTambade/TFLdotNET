
using System;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }

    // Constructor
    public Product(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Creating an array of Products
        Product[] products = new Product[5]
        {
            new Product(101, "Mouse", 500),
            new Product(102, "Keyboard", 800),
            new Product(103, "Monitor", 7000),
            new Product(104, "Laptop", 55000),
            new Product(105, "Pen Drive", 700)
        };

        // Display all products
        Console.WriteLine("Product Information");
        Console.WriteLine("--------------------------------");

        foreach (Product product in products)
        {
            Console.WriteLine(
                $"ID: {product.Id}, Name: {product.Name}, Price: {product.Price}"
            );
        }

        // Calculate total price
        double total = 0;

        foreach (Product product in products)
        {
            total += product.Price;
        }

        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Total Products: {products.Length}");
        Console.WriteLine($"Total Price: {total}");
    }
}
