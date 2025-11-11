using System;

public class Program
{
    public static void Main(string[] args)
    {
        ExceptionPractice exceptionHandler = new ExceptionPractice();
        
        exceptionHandler.HandleInputConversion();
        
        exceptionHandler.ValidatePassword();
    }
}