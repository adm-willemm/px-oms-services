namespace BuildingBlocks.Domain.Entities;

public partial class Address
{
    public Guid Id { get; set; }

    public Guid RegionId { get; set; }

    public string Line1 { get; set; } = null!;

    public string Line2 { get; set; } = null!;

    public string Line3 { get; set; } = null!;

    public string Line4 { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string? City { get; set; }

    public string GPSCoOrdinates { get; set; } = null!;

    public string LinkId { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCase> CRMCases { get; set; } = new List<CRMCase>();

    public virtual ICollection<CompanyAddress> CompanyAddresses { get; set; } = new List<CompanyAddress>();

    public virtual Region Region { get; set; } = null!;
}
