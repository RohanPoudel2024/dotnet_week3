using System;

public class NullOperations
{
    public void PerformNullChecks()
    {
        string username = null;
        
        Console.WriteLine("--- 1. Ternary Operator Check (?:) ---");
        
        string ternaryResult = (username == null) ? "Username is not available" : username;
        Console.WriteLine($"Result using ?: {ternaryResult}");
        
        username = "Alice_Smith";
        Console.WriteLine($"\n(Changed username to: {username})");
        string ternaryResult2 = (username == null) ? "Username is not available" : username;
        Console.WriteLine($"Result using ?: {ternaryResult2}");
        
        username = null; 
        
        Console.WriteLine("\n--- 2. Null-Coalescing Operator (??) ---");
        
        string coalescingResult = username ?? "Username is not available";
        Console.WriteLine($"Result using ?? : {coalescingResult}");

        Console.WriteLine("\n--- 3. Null-Coalescing Assignment Operator (??=) ---");
        
        Console.WriteLine($"Username before ??= is: {username}");
        
        username ??= "Guest_User_001"; 
        
        Console.WriteLine($"Updated value of username after ??= : {username}");
        
        Console.WriteLine($"\nUsername before second ??= is: {username}");
        username ??= "Another_New_User";
        Console.WriteLine($"Updated value of username after second ??= : {username}"); 
        
    }
}