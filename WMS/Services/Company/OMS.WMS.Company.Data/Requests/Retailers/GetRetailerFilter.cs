namespace OMS.WMS.Company.Data.Requests.Retailers;

public class GetRetailerFilter
{
    public string RetailerId { get; set; }
    public bool? Status { get; set; }
    public int RetailerTypeId { get; set; }
}