
using System;
using System.Collections.Generic;

// Product class
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }

    public Product(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}

// Catalog class
public class Catalog
{
    private List<Product> products = new List<Product>();

    // Indexer
    public Product this[int index]
    {
        get
        {
            if (index >= 0 && index < products.Count)
                return products[index];
            throw new IndexOutOfRangeException("Invalid product index!");
        }

        set
        {
            if (index >= 0 && index < products.Count)
                products[index] = value;
            else
                throw new IndexOutOfRangeException("Invalid product index!");
        }
    }

    // Add product
    public void AddProduct(Product p)
    {
        products.Add(p);
    }

    // Product count
    public int Count
    {
        get { return products.Count; }
    }
}

// Main program
class Program
{
    static void Main()
    {
        // Create Catalog object
        Catalog catalog = new Catalog();

        // Add products
        catalog.AddProduct(new Product(101, "Mouse", 500));
        catalog.AddProduct(new Product(102, "Keyboard", 800));
        catalog.AddProduct(new Product(103, "Monitor", 7000));

        // Access products using indexer
        Console.WriteLine("Product Catalog");

        for (int i = 0; i < catalog.Count; i++)
        {
            Product p = catalog[i];
            Console.WriteLine( $"{p.Id} | {p.Name} | ₹{p.Price}" );
        }

        // Update product using indexer
        catalog[0] = new Product(101, "Wireless Mouse", 900);
        Console.WriteLine("\nAfter Updating Product:");
        Product updatedProduct = catalog[0];
        Console.WriteLine($"{updatedProduct.Id} | " +$"{updatedProduct.Name} | " +$"₹{updatedProduct.Price}");
    }
}