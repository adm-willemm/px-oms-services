namespace OMS.WMS.Retailer.Data.Responses.Regions;

public class RegionResponse
{
    public int CountryId { get; set; }
    public int ProvinceId { get; set; }
    public string SubDistrict { get; set; }
    public string Code { get; set; }
    public string Description { get; set; }
    public int SortId { get; set; }
}
