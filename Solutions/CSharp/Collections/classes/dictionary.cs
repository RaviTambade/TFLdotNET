
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Create a Dictionary
        Dictionary<int, string> foodItems =
            new Dictionary<int, string>
            {
                { 1, "Soda" },
                { 2, "Burger" }
            };

        // Step 2: Display all food items
        Console.WriteLine("Food Menu:");

        foreach (KeyValuePair<int, string> item in foodItems)
        {
            Console.WriteLine("ID: " + item.Key +", Food: " + item.Value);
        }

        // Step 3: Add a new food item
        foodItems.Add(3, "Pizza");

        // Step 4: Access an item using its key
        Console.WriteLine("\nFood Item with ID 2: "+ foodItems[2]);

        // Step 5: Update an existing item
        foodItems[1] = "Cold Drink";

        // Step 6: Remove an item
        foodItems.Remove(2);

        // Step 7: Display updated dictionary
        Console.WriteLine("\nUpdated Food Menu:");

        foreach (var item in foodItems)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }

        // Step 8: Display total items
        Console.WriteLine("\nTotal Items: " + foodItems.Count);
    }
}
