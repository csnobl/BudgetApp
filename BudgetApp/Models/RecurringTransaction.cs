using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetApp.Models
{
    public class RecurringTransaction
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsIncome { get; set; }
        public string Frequency { get; set; } = "Monthly";
        public int? Month { get; set; }
        [NotMapped]
        public decimal MonthlyPortion => Frequency == "Monthly" ? Amount / 12m : Amount;
    }
}
