using BuildingBlocks.Domain.Entities.WareHouseEntities;

namespace BuildingBlocks.Domain.Models.Request.UtilitiesRequests.Barcode
{
    public class WarehouseBarcodeDto : BaseDtoType<WarehouseBarcodeDto, WarehouseBarcode>
    {
        public Guid WarehouseId { get; set; }
        public Guid BarcodeId { get; set; }
        public Guid ReferenceNo { get; set; }

        public BarcodeDto Barcode { get; set; } = null!;
        public WarehouseDto Warehouse { get; set; } = null!;
    }
}
