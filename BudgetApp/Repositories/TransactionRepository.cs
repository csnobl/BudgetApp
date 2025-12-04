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
    public class TransactionRepository : ITransactionRepository
    {
        private BudgetDbContext _context;

        public TransactionRepository() 
        { 
            _context = new BudgetDbContext();
        }
        public async Task AddTransactionAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTransactionAsync(int Id)
        {
            var transaction = await _context.Transactions.FindAsync(Id);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsForMonthAsync(int year, int month)
        {
            return await _context.Transactions
                .Where(t => t.Year == year && t.Month == month)
                .OrderBy(t => t.Id)
                .ToListAsync();
        }

        public async Task UpdateTransactionAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
        }
    }
}
