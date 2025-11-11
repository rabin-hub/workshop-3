using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("You entered: " + num);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid number format");
        }
        finally
        {
            Console.WriteLine("Program Executed");
        }

        Console.Write("Enter password: ");
        string password = Console.ReadLine();
        try
        {
            if (password.Length < 6)
                throw new Exception("Password must be at least 6 characters.");
            Console.WriteLine("Password satisfied the requirement");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
