/*
dotnet add package Dapper
dotnet add package Microsoft.Data.SqlClient
*/


/*

CREATE DATABASE TransflowerDB;
GO

USE TransflowerDB;
GO

CREATE TABLE Products
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);
GO

INSERT INTO Products (Name, Price)
VALUES
('Keyboard', 750),
('Mouse', 450),
('Monitor', 8500);
GO
*/

using System;
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}


public class Program
{
    public static void Main(string[] args)
    {
        string connectionString ="Server=localhost;Database=TransflowerDB;Trusted_Connection=True;TrustServerCertificate=True;";

        using (IDbConnection db =new SqlConnection(connectionString))
        {
            db.Open();

            // 1. READ: Retrieve all products
            Console.WriteLine("\n--- Product List ---");
            var products = db.Query<Product>("SELECT Id, Name, Price FROM Products");

            foreach (var product in products)
            {
                Console.WriteLine( $"{product.Id} - {product.Name} - ₹{product.Price}");
            }

            // 2. INSERT: Add a new product
            Console.WriteLine("\n--- Insert Product ---");
            var newProduct = new Product
            {
                Name = "Coffee Mug",
                Price = 149.99m
            };

            string insertQuery = @"INSERT INTO Products (Name, Price) VALUES (@Name, @Price)";
            int rowsInserted = db.Execute(insertQuery, newProduct);
            Console.WriteLine($"Rows inserted: {rowsInserted}");

            // 3. UPDATE: Modify an existing product
            Console.WriteLine("\n--- Update Product ---");
            var updatedProduct = new Product
            {
                Id = 1,
                Name = "Updated Keyboard",
                Price = 999.99m
            };

            string updateQuery =@"UPDATE Products  SET Name = @Name, Price = @Price   WHERE Id = @Id";
            int rowsUpdated = db.Execute(updateQuery, updatedProduct);
            Console.WriteLine($"Rows updated: {rowsUpdated}");

            // 4. DELETE: Remove a product
            Console.WriteLine("\n--- Delete Product ---");
            int productId = 2;
            string deleteQuery = "DELETE FROM Products WHERE Id = @Id";

            int rowsDeleted = db.Execute(deleteQuery, new { Id = productId });

            Console.WriteLine($"Rows deleted: {rowsDeleted}");

            // 5. READ AGAIN: Display final product list
            Console.WriteLine("\n--- Final Product List ---");

            var finalProducts = db.Query<Product>( "SELECT Id, Name, Price FROM Products");
            foreach (var product in finalProducts)
            {
                Console.WriteLine($"{product.Id} - {product.Name} - ₹{product.Price}");
            }
        }

        Console.WriteLine("\nDatabase operations completed.");
    }
}