namespace OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;

public class WarehouseTypeResponse
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool IsOperational { get; set; }
}
