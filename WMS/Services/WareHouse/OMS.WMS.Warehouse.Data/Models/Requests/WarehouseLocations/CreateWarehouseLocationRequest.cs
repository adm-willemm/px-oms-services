namespace OMS.WMS.Warehouse.Data.Models.Requests.WarehouseLocations;

public class CreateWarehouseLocationRequest
{
    public string Code { get; set; }
    public string Description { get; set; }
    public string Store { get; set; }
    public string BinNumber { get; set; }
}