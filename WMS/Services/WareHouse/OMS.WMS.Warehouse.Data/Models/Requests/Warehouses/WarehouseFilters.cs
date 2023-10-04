namespace OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

public class WarehouseFilters
{
    public Guid? CompanyId { get; set; }
    public Guid? WarehouseId { get; set; }
    public bool Status { get; set; } = true;
}
