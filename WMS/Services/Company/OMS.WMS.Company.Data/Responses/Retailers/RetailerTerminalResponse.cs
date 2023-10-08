namespace OMS.WMS.Company.Data.Responses.Retailers;

public class RetailerTerminalResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public int TerminalTypeId { get; set; }
    public Guid? RetailerTellerId { get; set; }
    public string TerminalNumber { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public string FinancialClass { get; set; } = null!;
    public string CommisionClass { get; set; } = null!;
    public DateTimeOffset? ActivationDate { get; set; }
}