using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingManager.Domain.Entities
{
    public class Expense : BaseEntity
    {
        public Guid ExpenseTypeId { get; set; }

        public ExpenseType ExpenseType { get; set; } = default!;

        public string Title { get; set; } = default!;

        public decimal TotalAmount { get; set; }

        public DateTime DueDate { get; set; }

        public string? Description { get; set; }

        public ICollection<UnitDebt> UnitDebts { get; set; }
            = new List<UnitDebt>();
    }
}
