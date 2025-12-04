using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace BudgetApp.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string Description { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsIncome { get; set; }
    }
}
