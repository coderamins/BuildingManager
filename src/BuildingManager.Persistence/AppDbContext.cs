using BuildingManager.Application.Interfaces;
using BuildingManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BuildingManager.Persistence
{
    public class AppDbContext : DbContext, IAppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Building> Buildings => Set<Building>();

        public DbSet<Unit> Units => Set<Unit>();

        public DbSet<ExpenseType> ExpenseTypes => Set<ExpenseType>();

        public DbSet<Expense> Expenses => Set<Expense>();

        public DbSet<UnitDebt> UnitDebts => Set<UnitDebt>();

        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Unit>()
                .Property(x => x.Area)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Expense>()
                .Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<UnitDebt>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);
        }
    }
}
