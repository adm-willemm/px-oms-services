namespace OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

public class CreateMobileWarehouseRequest
{
    public Guid PersonId { get; set; }

    public int VehicelTypeId { get; set; }

    public string MakeModel { get; set; }

    public string RegistrationNo { get; set; }
}