using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BudgetApp.Models;

namespace BudgetApp.Repositories
{
    public interface IRecurringTransactionRepository
    {
        Task<IEnumerable<RecurringTransaction>> GetAllAsync();
        Task<IEnumerable<RecurringTransaction>> GetForMonthAsync(int year, int month);
        Task AddRecurringTransactionAsync(RecurringTransaction recurringTransaction);
        Task UpdateRecurringTransactionAsync(RecurringTransaction recurringTransaction);
        Task DeleteRecurringTransactionAsync(int Id);
    }
}
