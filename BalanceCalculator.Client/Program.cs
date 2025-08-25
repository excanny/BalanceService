using BalanceCalculator.Core;
using System.Diagnostics;
using System.Transactions;
using Transaction = BalanceCalculator.Core.Transaction;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Daily Balance Calculator Demo ===\n");

        var service = new DailyBalanceCalculatorService();

        RunSample(service);

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static void RunSample(IDailyBalanceCalculatorService service)
    {
        Console.WriteLine("1. Daily Balance Print out");
        Console.WriteLine("===========================");

        // Sample transactions
        var transactions = new List<Transaction>
            {
                new Transaction { AccountId = "ACC001", Amount = 1000, Timestamp = new DateTime(2024, 1, 1) },
                new Transaction { AccountId = "ACC001", Amount = -200, Timestamp = new DateTime(2024, 1, 2) },
                new Transaction { AccountId = "ACC001", Amount = 150, Timestamp = new DateTime(2024, 1, 3) },
                new Transaction { AccountId = "ACC002", Amount = 500, Timestamp = new DateTime(2024, 1, 1) },
                new Transaction { AccountId = "ACC002", Amount = 300, Timestamp = new DateTime(2024, 1, 2) },
                new Transaction { AccountId = "ACC001", Amount = -50, Timestamp = new DateTime(2024, 1, 2) } // Same day
            };

        var balances = service.CalculateDailyBalances(transactions);

        foreach (var account in balances)
        {
            Console.WriteLine($"Account: {account.Key}");
            foreach (var balance in account.Value)
            {
                Console.WriteLine($"  {balance.Key:yyyy-MM-dd}: {balance.Value:C}");
            }
            Console.WriteLine();
        }

        var balanceOnDate = service.GetBalanceAtDate("ACC001", new DateTime(2024, 1, 2), balances);
        Console.WriteLine($"ACC001 balance on 2024-01-02: {balanceOnDate:C}");
    }
}