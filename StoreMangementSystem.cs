sing System;

using System.Linq;

using System.Collections.Generic;



namespace HelloWorld;



public class methodStore
{
    // 1️⃣ Global variables for store items and prices
    static string[] items = { "Bread", "Cake", "Chicken", "Okpa", "Parboiled Rice" };
    static int[] prices = { 1500, 1200, 2500, 500, 1700 };

    // 2️⃣ Entry point
    static void Main()
    {
        Console.WriteLine("      Welcome to our grocery store ");
        Console.WriteLine("-------------------------------------------------\n");

        while (true) // system keeps running for every buyer
        {
            DisplayItems();       // show available items
            HandleCustomer();     // handle one buyer
        }
    }

    // 3️⃣ Method to display available items
    static void DisplayItems()
    {
        Console.WriteLine("List of items available:\n");

        for (int i = 0; i < items.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i]} : ₦{prices[i]}");
        }
        Console.WriteLine();
    }

    // 4️⃣ Method to handle one customer session
    static void HandleCustomer()
    {
        int totalCost = 0;

        while (true) // one buyer can buy many items
        {
            Console.Write("Select the item number that you want to buy (or 0 to checkout): ");
            int selection = int.Parse(Console.ReadLine());

            if (selection == 0) // buyer finished buying
            {
                Checkout(totalCost);
                break;
            }

            if (selection < 1 || selection > items.Length)
            {
                Console.WriteLine("Invalid selection. Try again.\n");
                continue;
            }

            int index = selection - 1;
            int itemCost = GetItemCost(index);
            totalCost += itemCost;

            Console.WriteLine($"Subtotal = ₦{totalCost}\n");
        }
    }

    // 5️⃣ Method to calculate cost for a specific item
    static int GetItemCost(int index)
    {
        string itemName = items[index];
        int itemPrice = prices[index];

        Console.Write($"You selected {itemName}. Enter quantity: ");
        int quantity = int.Parse(Console.ReadLine());

        int cost = itemPrice * quantity;
        Console.WriteLine($"{quantity} {itemName}(s) added to cart. Cost = ₦{cost}");
        return cost;
    }

    // 6️⃣ Method to handle checkout
    static void Checkout(int totalCost)
    {
        Console.WriteLine($"\nYour total purchase is ₦{totalCost}");
        Console.WriteLine("Thank you for shopping with us!");
        Console.WriteLine("\nNext buyer coming...\n");
    }
}


