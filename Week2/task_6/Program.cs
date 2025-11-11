using System;
using System.Collections.Generic;

public class CollectionsTask
{
    public static void Main(string[] args)
    {
        // List<string> operations
        List<string> favoriteFruits = new List<string>
        {
            "Apple",
            "Banana",
            "Cherry"
        };

        favoriteFruits.Add("Grape");

        favoriteFruits.Remove("Banana");

        Console.WriteLine("Fruit List Contents:");
        foreach (string fruit in favoriteFruits)
        {
            Console.WriteLine(fruit);
        }
        Console.WriteLine();

        // Dictionary<int, string> operations
        Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
        {
            { 1, "Apple" },
            { 2, "Orange" },
            { 3, "Mango" }
        };

        fruitDictionary.Add(4, "Kiwi");

        Console.WriteLine("Fruit Dictionary Contents:");
        foreach (KeyValuePair<int, string> item in fruitDictionary)
        {
            Console.WriteLine($"ID: {item.Key}, Fruit: {item.Value}");
        }
    }
}