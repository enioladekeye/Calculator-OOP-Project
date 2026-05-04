using System;
public class Program
{
    static bool repeat = true;
    static string result;
    static string currentsign;
    static void Main(String[] args)
    {
        while (repeat)
        {
            string num1 = getNumber();
            string signGotten = getSign();

            if (signGotten == "+")
            {
                string num2 = getNumber();
                Calculator test = new Calculator();
                Console.WriteLine(test.Calculate(num1, signGotten, num2));
                end();
            }
            else if (signGotten == "-")
            {
                string num2 = getNumber();
                Calculator test = new Calculator();
                Console.WriteLine(test.Calculate(num1, signGotten, num2));
                end();
            }
            else if (signGotten == "*")
            {
                string num2 = getNumber();
                Calculator test = new Calculator();
                Console.WriteLine(test.Calculate(num1, signGotten, num2));
                end();
            }
            else if (signGotten == "/")
            {
                string num2 = getNumber();
                Calculator test = new Calculator();
                Console.WriteLine(test.Calculate(num1, signGotten, num2));
                end();
            }
            else if (signGotten == "p")
            {
                Primefactors test = new Primefactors(num1);
                if (test.isInt(num1))
                {
                    Console.WriteLine("The Prime Factors of " + num1 + " are: " + test.Factor());
                }

                end();

            }
            else
            {
                getSign();
            }

            /* runs the steps to get a sign from the player then if the sign is one of the calculators get another number otherwise if its
            the prime factor one just proceed ith factorization */




        }

    }

    static string getNumber()
    {
        Console.Write("Enter a number: ");
        string number = Console.ReadLine();
        return number;
    }

    static string getSign()
    {
        
        Console.WriteLine("Enter a sign (+ - * /) or to find the prime factors, enter p ");
        currentsign = Console.ReadLine();
        /* bunch of if statements */


        return currentsign;

    }

    static void end()
    {

        Console.WriteLine("\nagain? (y/n)");
        string answer = Console.ReadLine();
        if (answer == "y")
        {
            repeat = true;
        }
        else
        {
            repeat = false;
        }
    }
}

