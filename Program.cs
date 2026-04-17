using System;

namespace CTUSimpleATM
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Display Header
            Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====");
            Console.WriteLine();

            // 2. Interaction: Get User Name
            Console.WriteLine("HI , WHAT IS YOUR NAME?");
            string name = Console.ReadLine();
            Console.WriteLine();

            // 3. Greeting and Input Data
            Console.WriteLine($"WELCOME {name.ToUpper()}!");

            Console.Write("Enter account balance: ");
            decimal currentBalance = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter withdrawal amount: ");
            decimal withdrawalAmount = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine();

            // 4. Logic: Perform Calculation
            if (withdrawalAmount <= currentBalance)
            {
                decimal updatedBalance = currentBalance - withdrawalAmount;

                // 5. Display Results
                Console.WriteLine("Withdrawal successful!");

                // Formats the balance with two decimal places and a comma as shown in your image
                Console.WriteLine($"Updated Balance: {updatedBalance:N2}");

                // Displays current date and time in the specified format
                Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");
            }
            else
            {
                Console.WriteLine("Transaction Failed: Insufficient funds.");
            }

            // Keep console window open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}