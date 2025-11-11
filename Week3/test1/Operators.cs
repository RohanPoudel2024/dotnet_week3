using System;

public class Operators
{
    public void Add(int a, int b)
    {
        int sum = a + b;
        Console.WriteLine($"Addition of {a} and {b} is: {sum}");
    }

    public void Subtract(int a, int b)
    {
        int difference = a - b;
        Console.WriteLine($"Subtraction of {a} and {b} is: {difference}");
    }

    public void Multiply(int a, int b)
    {
        int product = a * b;
        Console.WriteLine($"Multiplication of {a} and {b} is: {product}");
    }

    public void Divide(int a, int b)
    {
        double result = (double)a / b;
        Console.WriteLine($"Division of {a} by {b} is: {result}");
    }

    public void OddEvenFinder(int number)
    {
        string message = (number % 2 == 0) ? "Even Number" : "Odd Number";
        Console.WriteLine($"The number {number} is an: {message}");
    }
}