using System;

class NullOperations
{
    public void PerformNullChecks()
    {
        string username = null;

        string message = (username == null) ? "Username is not available" : username;
        Console.WriteLine(message);

        Console.WriteLine(username ?? "Username is not available");

        username ??= "DefaultUser";
        Console.WriteLine("Updated username: " + username);
    }
}

class Program
{
    static void Main(string[] args)
    {
        NullOperations nullOps = new NullOperations();
        nullOps.PerformNullChecks();
        Console.ReadLine();
    }
}
