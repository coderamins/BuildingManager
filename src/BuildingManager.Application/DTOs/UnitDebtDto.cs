public class UnitDebtDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = default!;

    public decimal Amount { get; set; }

    public bool IsPaid { get; set; }

    public DateTime DueDate { get; set; }
}