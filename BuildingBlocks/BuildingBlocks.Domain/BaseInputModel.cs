namespace BuildingBlocks.Domain;

public record class BaseInputModel
{
    public Guid ActionBy { get; set; }
    public DateTimeOffset ActionDate { get; set; } = DateTimeOffset.Now;

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }
}