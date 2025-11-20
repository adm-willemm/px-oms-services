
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
    public bool? IsDeleted { get; set; } = null;

    public bool MustApplyFilter()
    {
        return

             this.FleetTypeId.HasValue && (this.FleetTypeId.Value > 0) ||
              this.FuelTypeId.HasValue && (this.FuelTypeId.Value > 0) ||
            this.IsActive.HasValue ||
            this.IsDeleted.HasValue ||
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
    public bool? IsActive { get; set; } = null;
    public string TryMatchVehicle { get; set; } = "";

    public Guid? VehicleId { get; set; }

    public string VehicleMake { get; set; } = "";
    public string VehicleModel { get; set; } = "";

    public string VehicleRegistationNumber { get; set; } = "";

    public string VehicleVINNumber { get; set; } = "";
    public int? FuelTypeId { get; set; } = null;
    public DateTime? PurchaseDate { get; set; }
    public Guid? SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
    public Guid? DriverId { get; set; }
    public string DriverFirstName { get; set; } = "";

    public string DriverSurname { get; set; } = "";

    public string TryMatchSupplier { get; set; } = "";

    public string TryMatchDriver { get; set; } = "";

    public bool MustApplyFilter()
    {
        return

            this.FuelTypeId.HasValue && (this.FuelTypeId.Value > 0) ||
            this.VehicleId.HasValue && (this.VehicleId.Value != null) ||
            this.PurchaseDate.HasValue ||
            this.IsActive.HasValue ||
            this.SupplierId.HasValue && (this.SupplierId.Value != null) ||
            this.DriverId.HasValue && (this.DriverId.Value != null) ||
            !string.IsNullOrEmpty(this.TryMatchDriver) ||
            !string.IsNullOrEmpty(this.TryMatchSupplier) ||
            !string.IsNullOrEmpty(this.TryMatchVehicle) ||
            !string.IsNullOrEmpty(this.VehicleMake) ||
            !string.IsNullOrEmpty(this.VehicleModel) ||
            !string.IsNullOrEmpty(this.VehicleRegistationNumber) ||
            !string.IsNullOrEmpty(this.VehicleVINNumber) ||
            !string.IsNullOrEmpty(this.SupplierName) ||
            !string.IsNullOrEmpty(this.DriverFirstName) ||
            !string.IsNullOrEmpty(this.DriverSurname);
    }
}

public class GetVehiclesAllocationFilter
{
    public bool? IsActive { get; set; } = null;
    public string TryMatchVehicle { get; set; } = "";

    public Guid? VehicleId { get; set; }
    public string VehicleMake { get; set; } = "";
    public string VehicleModel { get; set; } = "";
    public string VehicleRegistationNumber { get; set; } = "";
    public string VehicleVINNumber { get; set; } = "";
    public DateTime? AllocationDate { get; set; }
    public Guid? RegionId { get; set; }
    public string RegionName { get; set; } = "";
    public Guid? DriverId { get; set; }
    public string DriverFirstName { get; set; } = "";

    public string DriverSurname { get; set; } = "";

    public string TryMatchDriver { get; set; } = "";

    public bool MustApplyFilter()
    {
        return

            this.VehicleId.HasValue && (this.VehicleId.Value != null) ||
            this.AllocationDate.HasValue ||
            this.RegionId.HasValue && (this.RegionId.Value != null) ||
            this.DriverId.HasValue && (this.DriverId.Value != null) ||
            this.IsActive.HasValue ||
            !string.IsNullOrEmpty(this.TryMatchVehicle) ||
            !string.IsNullOrEmpty(this.TryMatchDriver) ||
            !string.IsNullOrEmpty(this.VehicleMake) ||
            !string.IsNullOrEmpty(this.VehicleModel) ||
            !string.IsNullOrEmpty(this.VehicleRegistationNumber) ||
            !string.IsNullOrEmpty(this.VehicleVINNumber) ||
            !string.IsNullOrEmpty(this.RegionName) ||
            !string.IsNullOrEmpty(this.DriverFirstName) ||
            !string.IsNullOrEmpty(this.DriverSurname);
    }

    
}
public class GetVehiclesRepairFilter
{
    public bool? IsActive { get; set; } = null;
    public string TryMatchVehicle { get; set; } = "";
    public Guid? VehicleId { get; set; }
    public DateTimeOffset? RepairDate { get; set; }
    public Guid? Supplier { get; set; }
    public Guid? DriverId { get; set; }
    public decimal? RepairCost { get; set; } = 0;
    public string? RepairsDone { get; set; } = "";
    public string VehicleRegistationNumber { get; set; } = "";
    public string DriverFirstName { get; set; } = "";
    public string DriverSurname { get; set; } = "";
    public string TryMatchDriver { get; set; } = "";
    public string VehicleVINNumber { get; set; } = "";
    public string TryMatchSupplier { get; set; } = "";

    public bool MustApplyFilter()
    {
        return

            this.VehicleId.HasValue && (this.VehicleId.Value != null) ||
            this.RepairDate.HasValue ||
            this.Supplier.HasValue && (this.Supplier.Value != null) ||
            this.DriverId.HasValue && (this.DriverId.Value != null) ||
            this.IsActive.HasValue ||
            !string.IsNullOrEmpty(this.TryMatchVehicle) ||
            !string.IsNullOrEmpty(this.TryMatchVehicle) ||
            !string.IsNullOrEmpty(this.TryMatchDriver) ||
            this.RepairCost.Value > 0 ||
            !string.IsNullOrEmpty(this.RepairsDone)||
            !string.IsNullOrEmpty(this.VehicleRegistationNumber) ||
            !string.IsNullOrEmpty(this.VehicleVINNumber) ||            
            !string.IsNullOrEmpty(this.DriverFirstName) ||
            !string.IsNullOrEmpty(this.DriverSurname); ;
    }
}

public class GetFleetManagementFilter
{
    public bool? IsActive { get; set; } = null;
    public string TryMatchVehicle { get; set; } = "";
    public Guid? RegionId { get; set; }
    public int? ProcessType { get; set; } = null;
    public string TryMatchDriver { get; set; } = "";

    public DateTime? DateFrom { get; set; }

    public DateTime? DateTo { get; set; }

    public DateTime? TransDateFrom { get; set; }

    public DateTime? TransDateTo { get; set; }

    public string CountryCurrencyCode { get; set; } = "";

    public string VehicleRegistationNumber { get; set; } = "";
    public string VehicleMake { get; set; } = "";
    public string VehicleModel { get; set; } = "";
    public string DriverFirstName { get; set; } = "";
    public string DriverSurname { get; set; } = "";

    public string CountryCode { get; set; } = "";

    public bool MustApplyFilter()
    {
        return

            this.ProcessType.HasValue && (this.ProcessType.Value > 0) ||
            this.DateFrom.HasValue ||
            this.DateTo.HasValue ||
            this.TransDateFrom.HasValue ||
            this.TransDateTo.HasValue ||
            this.IsActive.HasValue ||
            this.RegionId.HasValue && (this.RegionId.Value != null) ||
            !string.IsNullOrEmpty(this.CountryCurrencyCode) ||
            !string.IsNullOrEmpty(this.CountryCode) ||
            !string.IsNullOrEmpty(this.TryMatchVehicle) ||
            !string.IsNullOrEmpty(this.TryMatchDriver) ||
            !string.IsNullOrEmpty(this.VehicleRegistationNumber) ||
            !string.IsNullOrEmpty(this.VehicleMake) ||
            !string.IsNullOrEmpty(this.VehicleModel) ||
            !string.IsNullOrEmpty(this.DriverFirstName) ||
            !string.IsNullOrEmpty(this.DriverSurname);
    }


}
public class GetVehiclesReturnFilter
{
    public bool? IsActive { get; set; } = null;
    public string TryMatchVehicle { get; set; } = "";

    public Guid? VehicleId { get; set; }
    public string VehicleMake { get; set; } = "";
    public string VehicleModel { get; set; } = "";
    public string VehicleRegistationNumber { get; set; } = "";
    public string VehicleVINNumber { get; set; } = "";
    public DateTime? AllocationDate { get; set; }
    public Guid? RegionId { get; set; }
    public string RegionName { get; set; } = "";
    public Guid? DriverId { get; set; }
    public string DriverFirstName { get; set; } = "";

    public string DriverSurname { get; set; } = "";

    public string TryMatchDriver { get; set; } = "";

    public DateTime? ReturnDate { get; set; }

    public bool MustApplyFilter()
    {
        return

            this.VehicleId.HasValue && (this.VehicleId.Value != null) ||
            this.AllocationDate.HasValue ||
            this.RegionId.HasValue && (this.RegionId.Value != null) ||
            this.DriverId.HasValue && (this.DriverId.Value != null) ||
            this.IsActive.HasValue ||
            this.ReturnDate.HasValue ||
            !string.IsNullOrEmpty(this.TryMatchVehicle) ||
            !string.IsNullOrEmpty(this.TryMatchDriver) ||
            !string.IsNullOrEmpty(this.VehicleMake) ||
            !string.IsNullOrEmpty(this.VehicleModel) ||
            !string.IsNullOrEmpty(this.VehicleRegistationNumber) ||
            !string.IsNullOrEmpty(this.VehicleVINNumber) ||
            !string.IsNullOrEmpty(this.RegionName) ||
            !string.IsNullOrEmpty(this.DriverFirstName) ||
            !string.IsNullOrEmpty(this.DriverSurname);
    }


}