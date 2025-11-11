using System;

class Operators
{
    // Method to add two numbers
    public void Add(int a, int b)
    {
        Console.WriteLine($"Sum: {a + b}");
    }

    // Method to subtract two numbers
    public void Subtract(int a, int b)
    {
        Console.WriteLine($"Difference: {a - b}");
    }

    // Method to multiply two numbers
    public void Multiply(int a, int b)
    {
        Console.WriteLine($"Product: {a * b}");
    }

    // Method to divide two numbers
    public void Divide(int a, int b)
    {
        if (b != 0)
            Console.WriteLine($"Quotient: {a / b}");
        else
            Console.WriteLine("Error: Division by zero is not allowed.");
    }

    // Method to find Odd or Even using the ternary operator
    public void OddEvenFinder(int number)
    {
        string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
        Console.WriteLine(result);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Operators op = new Operators();

        // Calling methods
        op.Add(10, 5);
        op.Subtract(10, 5);
        op.Multiply(10, 5);
        op.Divide(10, 5);
        op.OddEvenFinder(10);
        op.OddEvenFinder(7);

        Console.ReadLine(); 
    }
}
