using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace BuildingManager.Application.Features.Expenses.Commands
{
    public class CreateExpenseCommand : IRequest<Guid>
    {
        public Guid ExpenseTypeId { get; set; }

        public string Title { get; set; } = default!;

        public decimal TotalAmount { get; set; }

        public DateTime DueDate { get; set; }

        public string? Description { get; set; }
    }
}
