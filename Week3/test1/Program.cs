using System;

public class Program
{
    public static void Main(string[] args)
    {
        Operators op = new Operators();

        Console.WriteLine("--- Task 1: Arithmetic Operators ---");
        op.Add(40, 2);
        op.Subtract(100, 15);
        op.Multiply(7, 9);
        op.Divide(51, 5);

        Console.WriteLine("\n--- Task 2: Ternary Operator ---");
        op.OddEvenFinder(33);
        op.OddEvenFinder(44);
    }
}