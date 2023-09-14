namespace OMS.WMS.Retailer.Data.Requests.Retailers;

public class UpdateTerminalRequest
{
    public int TerminalTypeId { get; set; }
    public Guid RetailerTellerId { get; set; }
    public string TerminalNumber { get; set; }
    public string TemplateName { get; set; }
    public string FinancialClass { get; set; }
    public string CommisionClass { get; set; }
    public DateTimeOffset? ActivationDate { get; set; }
}
