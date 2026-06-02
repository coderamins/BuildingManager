using BuildingManager.Domain.Entities;

public class UnitDebt : BaseEntity
{
    public Guid UnitId { get; set; }

    public Unit Unit { get; set; } = default!;
    public Guid ExpenseId { get; set; }
    public Expense Expense { get; set; } = default!;

    public decimal Amount { get; set; }

    public bool IsPaid { get; set; }

    public DateTime? PaidAt { get; set; }

    public ICollection<Payment> Payments { get; set; }
        = new List<Payment>();
}