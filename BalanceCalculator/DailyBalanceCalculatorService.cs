using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BalanceCalculator.Core
{
    public interface IDailyBalanceCalculatorService
    {
        Dictionary<string, SortedDictionary<DateTime, decimal>> CalculateDailyBalances(
            IEnumerable<Transaction> transactions);


        decimal GetBalanceAtDate(string accountId, DateTime date,
            Dictionary<string, SortedDictionary<DateTime, decimal>> balances);
    }

    public class DailyBalanceCalculatorService : IDailyBalanceCalculatorService
    {
        
        public Dictionary<string, SortedDictionary<DateTime, decimal>> CalculateDailyBalances(
            IEnumerable<Transaction> transactions)
        {
            if (transactions == null)
                throw new ArgumentNullException(nameof(transactions));

            var dailyTransactions = transactions
                .GroupBy(t => new { t.AccountId, Date = t.Timestamp.Date })
                .ToLookup(g => g.Key.AccountId, g => new { g.Key.Date, Amount = g.Sum(t => t.Amount) });

            var result = new Dictionary<string, SortedDictionary<DateTime, decimal>>();

      
            foreach (var accountGroup in dailyTransactions)
            {
                var accountId = accountGroup.Key;
                var dailyAmounts = accountGroup.OrderBy(x => x.Date).ToList();

                var balances = new SortedDictionary<DateTime, decimal>();
                decimal runningBalance = 0;

                foreach (var day in dailyAmounts)
                {
                    runningBalance += day.Amount;
                    balances[day.Date] = runningBalance;
                }

                result[accountId] = balances;
            }

            return result;
        }

        public decimal GetBalanceAtDate(string accountId, DateTime date,
            Dictionary<string, SortedDictionary<DateTime, decimal>> balances)
        {
            if (balances == null || !balances.TryGetValue(accountId, out var accountBalances))
                return 0;

            // Find the most recent balance on or before the requested date
            var relevantEntry = accountBalances
                .Where(kvp => kvp.Key <= date.Date)
                .LastOrDefault();

            return relevantEntry.Key == default ? 0 : relevantEntry.Value;
        }
    }
}
