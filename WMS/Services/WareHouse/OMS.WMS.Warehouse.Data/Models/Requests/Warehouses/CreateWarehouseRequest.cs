using OMS.WMS.Warehouse.Data.Models.Requests.WarehouseLocations;

namespace OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

public class CreateWarehouseRequest
{
    public Guid RegionId { get; set; }
    public int WarehouseTypeId { get; set; }
    public Guid? ParentWarehouseId { get; set; }
    public string Code { get; set; }
    public string Description { get; set; }
    public string GPSLocation { get; set; }
    public string Notes { get; set; }
    public int SageEvoTypeId { get; set; }
    public bool CanReceivePR { get; set; }
    public bool CanReceive { get; set; }
    public bool CanDispatch { get; set; }
    public bool AllowBuyInto { get; set; }
    public bool AllowSellFrom { get; set; }
    public bool AllowNegativeStock { get; set; }
    public bool AllowBinLocations { get; set; }
    public CreateWarehouseLocationRequest WarehouseLocationRequest { get; set; }
}