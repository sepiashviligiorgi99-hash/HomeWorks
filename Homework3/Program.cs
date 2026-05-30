using System;

class Homework
{
    static void Main()
    {
        // ============ დავალება 1: Login ============
        Console.WriteLine("=== დავალება 1: Login ===");

        string correctUsername = "admin";
        string correctPassword = "1234";

        Console.Write("Username: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        if (username == correctUsername && password == correctPassword)
        {
            Console.WriteLine("Welcome!");
        }
        else
        {
            Console.WriteLine("Access denied");
        }

        Console.WriteLine();

        // ============ დავალება 2: Calculator ============
        Console.WriteLine("=== დავალება 2: Calculator ===");

        Console.Write("რიცხვი 1: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("ოპერატორი (+ - * /): ");
        string op = Console.ReadLine();

        Console.Write("რიცხვი 2: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        switch (op)
        {
            case "+":
                Console.WriteLine("შედეგი: " + (num1 + num2));
                break;
            case "-":
                Console.WriteLine("შედეგი: " + (num1 - num2));
                break;
            case "*":
                Console.WriteLine("შედეგი: " + (num1 * num2));
                break;
            case "/":
                if (num2 == 0)
                {
                    Console.WriteLine("ნულზე გაყოფა შეუძლებელია");
                }
                else
                {
                    Console.WriteLine("შედეგი: " + (num1 / num2));
                }
                break;
            default:
                Console.WriteLine("არასწორი ოპერატორი");
                break;
        }

        Console.WriteLine();

        // ============ დავალება 3: ასაკი ============
        Console.WriteLine("=== დავალება 3: ასაკი ===");

        Console.Write("შეიყვანე ასაკი: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age >= 0 && age <= 12)
        {
            Console.WriteLine("ბავშვი");
        }
        else if (age >= 13 && age <= 19)
        {
            Console.WriteLine("თინეიჯერი");
        }
        else if (age >= 20 && age <= 64)
        {
            Console.WriteLine("ზრდასრული");
        }
        else if (age >= 65)
        {
            Console.WriteLine("პენსიონერი");
        }
        else
        {
            Console.WriteLine("არასწორი ასაკი");
        }
    }
}