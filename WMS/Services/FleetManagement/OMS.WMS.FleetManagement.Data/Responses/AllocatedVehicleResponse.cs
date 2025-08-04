

namespace OMS.WMS.FleetManagement.Data.Responses;

public record AllocatedVehicleResponse
{
    public Guid AllocationId { get; set; }
    public string VehicleDescription { get; set; } = null!;
}