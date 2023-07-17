namespace BuildingBlocks.Domain;

public abstract class BaseInputModel
{
    public Guid ActionBy { get; set; } 
    public DateTimeOffset ActionDate { get; set; } = DateTimeOffset.Now; 
}
