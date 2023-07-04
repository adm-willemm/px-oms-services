namespace OMS.WMS.Retailer.Data.Requests;

public class CreateRetailerProfileRequest
{
    public string? Country { get; set; }
    public string? Region { get; set; }
    public Guid CompanyId { get; set;}
    public string? RetailerName { get; set; }
    public string? TradingName { get; set; }
    public bool IsChain { get; set; } = false;
    public string? BusinessType { get; set; }
    public bool IsAutoCashedTicket { get; set; } = false;
    public string? Category { get; set; }
    public int RetailerTypeId { get; set; }
    public double SalesLimit { get; set; } = 1000;
    public string? ChannelIdentificationNumber { get; set; }
    public string? CompanyRegistrationNumber { get; set; }
    public bool IsVatRegistered { get; set; } = false;
    public string? VatNumber { get; set; }
    public string? SalesCommission { get; set; }
    public string? ValidationsCommission { get; set; }
    public int? FinancialClassId { get; set; } = 1;
    public string? Description { get; set; }
    public string? Segment { get; set; }
    public List<CreateTerminalRequest>? TerminalRequests { get; set; }
}