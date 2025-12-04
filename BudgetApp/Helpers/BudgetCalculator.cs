using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BudgetApp.Models;

namespace BudgetApp.Helpers
{
    public static class BudgetCalculator
    {
        public static (decimal totalIncome, decimal totalExpenses, decimal netBalance) CalculcateTotals
            (IEnumerable<Transaction> transactions, IEnumerable<RecurringTransaction> recurringTransactions)
        {
            var recurringMonthlyValues = recurringTransactions
                .Select(r => new
                {
                    IsIncome = r.IsIncome,
                    MonthlyAmount = r.Frequency == "Monthly" 
                    ? r.Amount / 12m
                    : r.Amount
                });

            var totalIncome = transactions
                .Where(t => t.IsIncome)
                .Sum(t => t.Amount)
                +
                recurringMonthlyValues
                .Where(t => t.IsIncome)
                .Sum(t => t.MonthlyAmount);

            var totalExpenses = transactions
                .Where(t => !t.IsIncome)
                .Sum(t => t.Amount)
                +
                recurringMonthlyValues
                .Where(t => !t.IsIncome)
                .Sum(t => t.MonthlyAmount);

            var netBalance = totalIncome - totalExpenses;
            return (totalIncome, totalExpenses, netBalance);
        }
    }
}
