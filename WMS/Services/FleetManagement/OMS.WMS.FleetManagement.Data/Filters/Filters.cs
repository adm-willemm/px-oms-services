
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

public class GetVehiclesFuelFilter
{
    public string TryMatch { get; set; } = "";

    public Guid? VehicleId { get; set; }

    public string VehicleRegistationNumber { get; set; } = "";

    public string VehicleVINNumber { get; set; } = "";
    public int? FuelTypeId { get; set; } = null;
    public DateTime? PurchaseDate { get; set; }
    public Guid? SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
    public Guid? DriverId { get; set; }
    public string DriverFirstName { get; set; } = "";

    public string DriverSurname { get; set; } = "";

    public bool MustApplyFilter()
    {
        return

            this.FuelTypeId.HasValue && (this.FuelTypeId.Value > 0) ||
            this.VehicleId.HasValue && (this.VehicleId.Value != null) ||
            this.PurchaseDate.HasValue ||
            this.SupplierId.HasValue && (this.SupplierId.Value != null) ||
            this.DriverId.HasValue && (this.DriverId.Value != null) ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.VehicleRegistationNumber) ||
            !string.IsNullOrEmpty(this.VehicleVINNumber) ||
            !string.IsNullOrEmpty(this.SupplierName) ||
            !string.IsNullOrEmpty(this.DriverFirstName) ||
            !string.IsNullOrEmpty(this.DriverSurname);
    }
}