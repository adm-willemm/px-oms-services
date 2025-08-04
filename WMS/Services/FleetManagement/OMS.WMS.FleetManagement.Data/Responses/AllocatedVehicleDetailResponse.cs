

namespace OMS.WMS.FleetManagement.Data.Responses;

public record AllocatedVehicleDetailResponse
{
    public Guid AllocationId { get; set; }
    public string VehicleDescription { get; set; } = null!;

    public DateTimeOffset AllocationDate { get; set; }
    public TimeSpan? AllocationTime { get; set; }
    public Guid VehicleId { get; set; }

    public Guid DriverId { get; set; }
}