using BudgetApp.Data;
using BudgetApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetApp.Repositories
{
    class RecurringTransactionRepository : IRecurringTransactionRepository
    {
        private BudgetDbContext _context;

        public RecurringTransactionRepository() 
        { 
            _context = new BudgetDbContext();
        }
        public async Task AddRecurringTransactionAsync(RecurringTransaction recurringTransaction)
        {
            await _context.RecurringTransactions.AddAsync(recurringTransaction);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRecurringTransactionAsync(int Id)
        {
            var recurringTransaction = await _context.RecurringTransactions.FindAsync(Id);

            if(recurringTransaction != null)
            {
                _context.RecurringTransactions.Remove(recurringTransaction);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<RecurringTransaction>> GetForMonthAsync(int year, int month)
        {
            var firstOfMonth = new DateTime(year, month, 1);
            var firstOfNextMonth = firstOfMonth.AddMonths(1);

            return await _context.RecurringTransactions
                .Where(r => r.StartDate < firstOfNextMonth &&
                (r.EndDate == null || r.EndDate >= firstOfMonth))
                .Where(r => r.Frequency == "Monthly" 
                ||
                (r.Frequency == "Yearly" && r.Month == month))
                .ToListAsync();
        }

        public async Task<IEnumerable<RecurringTransaction>> GetAllAsync()
        {
            return await _context.RecurringTransactions.ToListAsync();
        }

        public async Task UpdateRecurringTransactionAsync(RecurringTransaction recurringTransaction)
        {
            _context.RecurringTransactions.Update(recurringTransaction);
            await _context.SaveChangesAsync();
        }
    }
}
