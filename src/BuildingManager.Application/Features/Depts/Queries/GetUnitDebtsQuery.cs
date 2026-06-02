using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuildingManager.Application.Interfaces;
using MediatR;

namespace BuildingManager.Application.Features.Depts.Queries
{
    public class GetUnitDebtsQuery
       : IRequest<List<UnitDebtDto>>
    {
        public Guid UnitId { get; set; }
    }

    public class GetUnitDebtsQueryHandler
    : IRequestHandler<
        GetUnitDebtsQuery,
        List<UnitDebtDto>>
    {
        private readonly IAppDbContext _context;

        public GetUnitDebtsQueryHandler(
            IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UnitDebtDto>> Handle(
            GetUnitDebtsQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.UnitDebts
                .Include(x => x.Expense)
                .Where(x => x.UnitId == request.UnitId)
                .Select(x => new UnitDebtDto
                {
                    Id = x.Id,
                    Title = x.Expense.Title,
                    Amount = x.Amount,
                    DueDate = x.Expense.DueDate,
                    IsPaid = x.IsPaid
                })
                .ToListAsync(cancellationToken);
        }
    }
}
