using System;

public class ArrayTask
{
    public static void Main(string[] args)
    {
        int[] favoriteNumbers = { 23, 7, 42, 11, 5 };
        Console.WriteLine("Initial Array:");
        foreach (int num in favoriteNumbers)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
        Console.WriteLine();

        Array.Sort(favoriteNumbers);
        Console.WriteLine("Sorted Array (Ascending):");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.Write(favoriteNumbers[i] + " ");
        }
        Console.WriteLine();

        Array.Reverse(favoriteNumbers);
        Console.WriteLine("Reversed Array (Descending):");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.Write(favoriteNumbers[i] + " ");
        }
        Console.WriteLine();

        int numberToFind = 11;
        int position = Array.IndexOf(favoriteNumbers, numberToFind);

        Console.WriteLine($"\nFinding position of {numberToFind}:");

        if (position != -1)
        {
            Console.WriteLine($"The number {numberToFind} is found at index: {position}");
        }
        else
        {
            Console.WriteLine($"The number {numberToFind} was not found.");
        }
    }
}