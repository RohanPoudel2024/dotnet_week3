using System;

public class Task3
{
    public static void Main(string[] args)
    {

        // Integer Types
        byte myByte = 255;                      
        short myShort = 32000;                
        int myInt = 42;                        
        long myLong = 9000000000L;              

        // Floating-Point Types
        float myFloat = 1.2345f;               
        double myDouble = 123.456789;          
        decimal myDecimal = 99.99m;             

        // Other Types
        char myChar = 'A';                      
        bool myBool = true;                   

        string intAsString = myInt.ToString();

        string stringToConvert = "3.14";
        double stringAsDouble = Convert.ToDouble(stringToConvert);


        Console.WriteLine("\n 4. Printing Variables and Types ");

        Console.WriteLine($"Type: {myByte.GetType().Name}, Variable: myByte, Value: {myByte}");
        Console.WriteLine($"Type: {myShort.GetType().Name}, Variable: myShort, Value: {myShort}");
        Console.WriteLine($"Type: {myInt.GetType().Name}, Variable: myInt, Value: {myInt}");
        Console.WriteLine($"Type: {myLong.GetType().Name}, Variable: myLong, Value: {myLong}");
        Console.WriteLine($"Type: {myFloat.GetType().Name}, Variable: myFloat, Value: {myFloat}");
        Console.WriteLine($"Type: {myDouble.GetType().Name}, Variable: myDouble, Value: {myDouble}");
        Console.WriteLine($"Type: {myDecimal.GetType().Name}, Variable: myDecimal, Value: {myDecimal}");
        Console.WriteLine($"Type: {myChar.GetType().Name}, Variable: myChar, Value: {myChar}");
        Console.WriteLine($"Type: {myBool.GetType().Name}, Variable: myBool, Value: {myBool}");

        Console.WriteLine($"Conversion (int to string): Type: {intAsString.GetType().Name}, Variable: intAsString, Value: {intAsString}");
        Console.WriteLine($"Conversion (string to double): Type: {stringAsDouble.GetType().Name}, Variable: stringAsDouble, Value: {stringAsDouble}");
    }
}