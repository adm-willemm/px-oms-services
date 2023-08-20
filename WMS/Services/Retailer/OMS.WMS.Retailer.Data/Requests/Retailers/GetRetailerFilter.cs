namespace OMS.WMS.Retailer.Data.Requests.Retailers;

public class GetRetailerFilter
{
    public string RetailerId { get; set; }
    public int RetailerStatusId { get; set; }
    public bool Status { get; set; } = true;
    public int RetailerTypeId { get; set; }
}