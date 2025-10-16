using System;
using MiniBank.Services;

class Program
{
    static void Main()
    {
        var registry = new AccountRegistry();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("=== MINIBANK ===");
            Console.WriteLine("1. List accounts");
            Console.WriteLine("2. Create account");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. View statement");
            Console.WriteLine("6. Run month-end");
            Console.WriteLine("7. Exit");
            Console.Write("Select: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    registry.ListAccounts();
                    break;
                case "2":
                    registry.CreateAccount();
                    break;
                case "3":
                    registry.Deposit();
                    break;
                case "4":
                    registry.Withdraw();
                    break;
                case "5":
                    registry.ViewStatement();
                    break;
                case "6":
                    registry.RunMonthEnd();
                    break;
                case "7":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }

            Console.WriteLine();
        }

        Console.WriteLine("Goodbye.");
    }
}