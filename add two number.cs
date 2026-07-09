using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int firstNumber = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        int secondNumber = Convert.ToInt32(Console.ReadLine());

        int sum = firstNumber + secondNumber;

        Console.WriteLine("The sum is: " + sum);
    }
}
