using System;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter your First Number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter your Second Number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter your Third Number: ");
        int num3 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter your Fourth Number: ");
        int num4 = Convert.ToInt32(Console.ReadLine());

        int greatest;

        if (num1 >= num2)
        {
            if (num1 >= num3)
            {
                if (num1 >= num4)
                {
                    greatest = num1;
                }
                else
                {
                    greatest = num4;
                }
            }
            else
            {
                if (num3 >= num4)
                {
                    greatest = num3;
                }
                else
                {
                    greatest = num4;
                }
            }
        }
        else
        {
            if (num2 >= num3)
            {
                if (num2 >= num4)
                {
                    greatest = num2;
                }
                else
                {
                    greatest = num4;
                }
            }
            else
            {
                if (num3 >= num4)
                {
                    greatest = num3;
                }
                else
                {
                    greatest = num4;
                }
            }
        }

        Console.WriteLine("\n--- Result ---");
        Console.WriteLine("The greatest number is: " + greatest);
    }
}