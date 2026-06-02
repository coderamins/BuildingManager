    public class DebtRepository : IDebtRepository
{
    private readonly AppDbContext _context;
    
    public async Task<Debt> AddAsync(Debt debt)
    {
        await _context.Debts.AddAsync(debt);
        await _context.SaveChangesAsync();
        return debt;
    }
}