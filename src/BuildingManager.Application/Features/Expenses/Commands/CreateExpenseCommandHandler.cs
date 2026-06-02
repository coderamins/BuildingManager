using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuildingManager.Application.Interfaces;
using BuildingManager.Domain.Entities;
using MediatR;

namespace BuildingManager.Application.Features.Expenses.Commands
{
    public class CreateExpenseCommandHandler
       : IRequestHandler<CreateExpenseCommand, Guid>
    {
        private readonly IAppDbContext _context;

        public CreateExpenseCommandHandler(
            IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(
            CreateExpenseCommand request,
            CancellationToken cancellationToken)
        {
            var expense = new Expense
            {
                Id = Guid.NewGuid(),
                ExpenseTypeId = request.ExpenseTypeId,
                Title = request.Title,
                TotalAmount = request.TotalAmount,
                DueDate = request.DueDate,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Expenses.Add(expense);

            await _context.SaveChangesAsync(cancellationToken);

            return expense.Id;
        }
    }
}
