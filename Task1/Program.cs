using System;

public class Operators
{
    public void Add(int a, int b)
    {
        Console.WriteLine("Sum of two numbers: " + (a + b));
    }

    public void Subtract(int a, int b)
    {
        Console.WriteLine("Difference of two numbers: " + (a - b));
    }

    public void Multiply(int a, int b)
    {
        Console.WriteLine("Product: " + (a * b));
    }

    public void Divide(int a, int b)
    {
        if (b != 0)
        {
            Console.WriteLine("Result of Division: " + ((double)a / b));
        }
        else
        {
            Console.WriteLine("Cannot divide by zero!");
        }
    }

    public void OddEvenFinder(int number)
    {
        string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
        Console.WriteLine(result);
    }

    static void Main(string[] args)
    {
        Operators op = new Operators();

        op.Add(8, 6);
        op.Subtract(5, 2);
        op.Multiply(10, 5);
        op.Divide(15, 3);
        op.OddEvenFinder(9);
    }
}
