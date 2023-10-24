namespace OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

public class UpdateMobileWarehouseRequest
{
    public Guid CompanyId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid PersonId { get; set; }

    public int VehicelTypeId { get; set; }

    public string MakeModel { get; set; }

    public string RegistrationNo { get; set; }
}