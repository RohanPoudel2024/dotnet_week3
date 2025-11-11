using System;

public class DateTimeTask
{
    public static void Main(string[] args)
    {
        DateTime birthDate = new DateTime(1995, 5, 15);
        DateTime currentDate = DateTime.Today;

        Console.WriteLine("Date Information");
        Console.WriteLine($"Your Birthdate: {birthDate.ToShortDateString()}");
        Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");

        TimeSpan ageTimeSpan = currentDate - birthDate;
        int ageInYears = (int)(ageTimeSpan.TotalDays / 365.25);

        Console.WriteLine($"Age Calculated (in days): {ageTimeSpan.TotalDays:N0} days");
        Console.WriteLine($"Age Calculated (in years): {ageInYears} years");
        Console.WriteLine();

        DateTime newDate = birthDate.AddDays(10);
        Console.WriteLine("Date Manipulation");
        Console.WriteLine($"Birthdate + 10 Days: {newDate.ToShortDateString()}");
    }
}