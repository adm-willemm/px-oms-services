
namespace OMS.WMS.Mobile.Domain.Models;

public class InitDeviceLinkRequest
{
    public Guid PersonId { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }
}
