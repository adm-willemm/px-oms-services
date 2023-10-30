using Newtonsoft.Json;

namespace OMS.WMS.Inventory.Service.Models.Output
{

    public record UomOutputPaginatedData : PageDetails
    {
        public int TotalUoms { get; set; } = 0;  

        [JsonProperty(Order = 2)] 
        public List<UomOutputModel>? UomData { get; set; }
    }

    public record UomOutputModel : BaseOutputModel
    {
        public UomCategoryOutputModel? UOMCategory { get; set; }
    }

    public record UomCategoryOutputModel : BaseOutputModel
    {
    }
}
