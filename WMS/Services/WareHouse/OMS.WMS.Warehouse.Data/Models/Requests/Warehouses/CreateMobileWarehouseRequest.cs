namespace OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

public class CreateMobileWarehouseRequest
{
    public Guid CompanyId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid PersonId { get; set; }

    public int VehicleTypeId { get; set; } 

    public string MakeModel { get; set; }

    public string RegistrationNo { get; set; }
}