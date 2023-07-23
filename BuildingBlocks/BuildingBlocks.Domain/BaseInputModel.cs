namespace BuildingBlocks.Domain;

public record class BaseInputModel
{
    public Guid ActionBy { get; set; } 
    public DateTimeOffset ActionDate { get; set; } = DateTimeOffset.Now; 
}
