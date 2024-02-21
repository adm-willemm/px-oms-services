
namespace BuildingBlocks.Domain.Models.Request;

public class UpdatePersonSubRequest
{
    public Guid PersonId { get; set; }
    public Guid SubId { get; set; }
    public Guid CurrentUserId { get; set; }
}
