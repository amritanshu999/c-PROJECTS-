using System;
class InputOutputExample
{
    static void Run()
    {
        Console.WriteLine("Write your name:");
        string userName = Console.ReadLine() ?? "";
        Console.WriteLine("Hello " + userName + "!");
    }
}
