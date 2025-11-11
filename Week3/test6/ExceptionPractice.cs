using System;

public class ExceptionPractice
{
    public void HandleInputConversion()
    {
        Console.WriteLine("\n--- Task 6.1: Try-Catch-Finally ---");
        Console.Write("Enter a number to convert to integer: ");
        string input = Console.ReadLine();
        
        try
        {
            int number = Convert.ToInt32(input);
            Console.WriteLine($"Successfully converted number: {number}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid number format");
        }
        finally
        {
            Console.WriteLine("Program Executed");
        }
    }

    public void ValidatePassword()
    {
        Console.WriteLine("\n--- Task 6.2: Custom Exception (throw) ---");
        Console.Write("Enter a password (must be at least 6 characters): ");
        string password = Console.ReadLine();
        
        try
        {
            if (password.Length < 6)
            {
                throw new Exception("Password must be at least 6 characters.");
            }
            
            Console.WriteLine("Password satisfied the requirement.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}