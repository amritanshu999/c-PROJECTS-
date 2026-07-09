using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Write your name:");
        string userName = Console.ReadLine() ?? "";
        Console.WriteLine("Hello " + userName + "!");
    }
}
