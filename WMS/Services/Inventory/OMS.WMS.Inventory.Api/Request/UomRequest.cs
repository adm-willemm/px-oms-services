namespace OMS.WMS.Uom.Api.Request
{
    public record CreateUomRequest 
    {
        public int UOMCategoryId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateUomRequest
    { 
        public int? UomId { get; set; }
        public int? UOMCategoryId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
    }
}
