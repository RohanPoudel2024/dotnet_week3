using System;

public class LoopPractice
{
    public void CalculateSumWithForLoop()
    {
        Console.Write("Enter a number N to calculate the sum from 1 to N: ");
        string input = Console.ReadLine();
        
        if (int.TryParse(input, out int n) && n > 0)
        {
            int sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += i;
            }
            Console.WriteLine($"The sum from 1 to {n} is: {sum}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a positive integer.");
        }
    }

    public void PrintNumbersWithWhileLoop()
    {
        Console.WriteLine("\n--- While Loop with continue and break ---");
        int i = 1;
        
        while (i <= 20)
        {
            if (i == 15)
            {
                break;
            }
            
            if (i % 4 == 0)
            {
                i++;
                continue;
            }
            
            Console.WriteLine($"Number: {i}");
            i++;
        }
        Console.WriteLine("Loop stopped because number reached 15.");
    }

    public void SumArrayWithForeachLoop()
    {
        Console.WriteLine("\n--- Foreach Loop to sum array elements ---");
        int[] numbers = { 10, 5, 20, 15, 8 };
        int totalSum = 0;
        
        foreach (int number in numbers)
        {
            totalSum += number;
        }
        
        Console.WriteLine($"Array elements: 10, 5, 20, 15, 8");
        Console.WriteLine($"The sum of all elements in the array is: {totalSum}");
    }
}