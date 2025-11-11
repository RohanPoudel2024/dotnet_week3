class Program
{
    static void Main()
    {
        // making the object of the circle class to use the non static content in the static methods.
        Circle c = new Circle();
		
        // printing value for the confirmation.
        Console.WriteLine(c.PI);
		
        /* trying to modify the value of pi which is causing compilation error because
         the value of pi is declared with const which is not meant to modify. */
        c.PI = 2;
    }
}