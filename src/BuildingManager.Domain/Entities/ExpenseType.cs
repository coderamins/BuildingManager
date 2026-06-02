using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingManager.Domain.Entities
{
    public class ExpenseType : BaseEntity
    {
        public string Title { get; set; } = default!;
    }
}
