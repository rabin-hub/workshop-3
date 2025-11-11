using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number (N): ");
        int N = Convert.ToInt32(Console.ReadLine());
        int sum = 0;
        for (int i = 1; i <= N; i++)
        {
            sum += i;
        }
        Console.WriteLine("Sum from 1 to " + N + " = " + sum);

        int num = 1;
        while (num <= 20)
        {
            if (num % 4 == 0)
            {
                num++;
                continue;
            }
            if (num == 15)
                break;
            Console.WriteLine(num);
            num++;
        }

        int[] numbers = { 5, 10, 15, 20, 25 };
        int total = 0;
        foreach (int x in numbers)
        {
            total += x;
        }
        Console.WriteLine("Sum of array elements = " + total);
    }
}
