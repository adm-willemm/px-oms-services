
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.FleetManagement.Data.Filters;

public class GetVehiclesFilter
{
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";

    public string Make { get; set; } = "";
    public string Model { get; set; } = "";

    public string RegistrationNumber { get; set; } = "";

    public string VINNumber { get; set; } = "";

    public int? FleetTypeId { get; set; } = null;
    public int? FuelTypeId { get; set; } = null;

    public DateTime? PurchaseDate { get; set; }

    public int? VehicleStatusId { get; set; } = null;

    public DateTime? WarrantExpiryDate { get; set; }

    public bool MustApplyFilter()
    {
        return

             this.FleetTypeId.HasValue && (this.FleetTypeId.Value > 0) ||
              this.FuelTypeId.HasValue && (this.FuelTypeId.Value > 0) ||
            this.IsActive.HasValue ||
            this.PurchaseDate.HasValue ||
            this.VehicleStatusId.HasValue && (this.VehicleStatusId.Value > 0) ||
            this.WarrantExpiryDate.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.Make) ||
            !string.IsNullOrEmpty(this.Model) ||
            !string.IsNullOrEmpty(this.RegistrationNumber) ||
            !string.IsNullOrEmpty(this.VINNumber);
    }
}