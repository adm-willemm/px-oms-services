using BuildingBlocks.Domain.Entities.UtilitiesEntities.BarcodeEntities;

namespace BuildingBlocks.Domain.Models.Request.UtilitiesRequests.Barcode
{
    public class BarcodeDto : BaseDtoType<BarcodeDto, Entities.UtilitiesEntities.BarcodeEntities.Barcode>
    {
        public int BarcodeTypeId { get; set; }
        public string Value { get; set; } = null!;

        public BarcodeTypeDto BarcodeType { get; set; } = null!;
        public List<DocumentBarcodeDto> DocumentBarcodes { get; } = new List<DocumentBarcodeDto>();
        public List<InventoryBarcodeDto> InventoryBarcodes { get; } = new List<InventoryBarcodeDto>();
        public List<WarehouseBarcodeDto> WarehouseBarcodes { get; } = new List<WarehouseBarcodeDto>();
        public List<WarehouseLocationBarcodeDto> WarehouseLocationBarcodes { get; } = new List<WarehouseLocationBarcodeDto>();
        public List<PhotoDto> Photos { get; } = new List<PhotoDto>();
        public List<ProductDto> Products { get; } = new List<ProductDto>();
    }
    public class BarcodeTypeDto : BaseDtoReferenceType<BarcodeTypeDto, BarcodeType>
    {
        public List<BarcodeDto> Barcodes { get; } = new List<BarcodeDto>();
    }
}
