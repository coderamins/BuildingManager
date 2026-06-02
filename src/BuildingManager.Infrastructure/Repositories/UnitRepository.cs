public class UnitRepository : IUnitRepository
{
    private readonly AppDbContext _context;
    
    public UnitRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<Unit> GetByIdAsync(int id)
    {
        return await _context.Units.FindAsync(id);
    }
    
    public async Task<List<Unit>> GetAllAsync()
    {
        return await _context.Units.OrderBy(u => u.Number).ToListAsync();
    }
}