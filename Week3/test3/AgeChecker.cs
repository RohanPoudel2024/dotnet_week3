using System;

public class AgeChecker
{
    public void CheckAgeCategory()
    {
        Console.Write("Enter your age (integer): ");
        string input = Console.ReadLine();
        
        if (int.TryParse(input, out int age))
        {
            Console.WriteLine("\n--- Age Category Check (If-Else If-Else) ---");
            
            if (age < 13)
            {
                Console.WriteLine($"Age {age}: Child");
            }
            else if (age >= 13 && age <= 19)
            {
                Console.WriteLine($"Age {age}: Teenager");
            }
            else
            {
                Console.WriteLine($"Age {age}: Adult");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid number for age.");
        }
    }
}