using BuildingManager.Domain.Entities;

public class Unit : BaseEntity
{
    public Guid BuildingId { get; set; }

    public Building Building { get; set; } = default!;

    public string UnitNumber { get; set; } = default!;

    public int Floor { get; set; }

    public decimal Area { get; set; }

    public string OwnerName { get; set; } = default!;

    public string? TenantName { get; set; }

    public string PhoneNumber { get; set; } = default!;

    public ICollection<UnitDebt> Debts { get; set; }
        = new List<UnitDebt>();
}