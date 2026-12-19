
using System;

public class Product
{
    // 1. Data Members (Fields)
    private int productId;
    private string productName;
    private double price;

    // 2. Properties
    public int ProductId
    {
        get { return productId; }
        set { productId = value; }
    }

    public string ProductName
    {
        get { return productName; }
        set { productName = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    // 3. Constructor
    public Product()
    {
        productId = 0;
        productName = "Unknown";
        price = 0;

        Console.WriteLine("Default constructor called.");
    }

    // Parameterized Constructor
    public Product(int id, string name, double amount)
    {
        productId = id;
        productName = name;
        price = amount;

        Console.WriteLine("Parameterized constructor called.");
    }

    // 4. Member Functions (Methods)
    public void Display()
    {
        Console.WriteLine("----------------------");
        Console.WriteLine("Product Details");
        Console.WriteLine("----------------------");

        Console.WriteLine($"Product ID   : {ProductId}");
        Console.WriteLine($"Product Name : {ProductName}");
        Console.WriteLine($"Price        : {Price}");
    }

    public void ApplyDiscount(double discount)
    {
        price = price - discount;
    }

    // 5. Destructor (Finalizer)
    ~Product()
    {
        Console.WriteLine($"Finalizer called for {productName}");
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Object Oriented Programming");

        // Object 1: Default Constructor
        Product p1 = new Product();

        p1.ProductId = 101;
        p1.ProductName = "Laptop";
        p1.Price = 55000;

        p1.Display();

        // Object 2: Parameterized Constructor
        Product p2 = new Product(102, "Mobile",25000);

        p2.Display();

        // Calling member function
        Console.WriteLine("\nApplying Discount...");

        p2.ApplyDiscount(2000);

        p2.Display();

        // Remove object references
        p1 = null;
        p2 = null;

        Console.WriteLine("\nMain method completed.");

        // Request Garbage Collection
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Console.WriteLine("Finalization completed.");
        Console.ReadLine();
    }
}

