using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingManager.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid UnitDebtId { get; set; }

        public UnitDebt UnitDebt { get; set; } = default!;

        public decimal Amount { get; set; }

        public string Gateway { get; set; } = default!;

        public string TransactionCode { get; set; } = default!;

        public string Status { get; set; } = default!;
    }
}
