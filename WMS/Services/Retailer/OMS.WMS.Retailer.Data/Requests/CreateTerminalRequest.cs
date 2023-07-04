namespace OMS.WMS.Retailer.Data.Requests;

public class CreateTerminalRequest
{
    public int TerminalTypeId { get; set; } = 1;
    public string? Make { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
}