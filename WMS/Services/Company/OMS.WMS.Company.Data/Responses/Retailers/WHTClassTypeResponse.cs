using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Company.Data.Responses.Retailers;

public record WHTClassTypeResponse
{
    public int Id { get; set; }
    public int WHTTypeId { get; set; }
    public string WHTCode { get; set; }
    public string Code { get; set; }
    public string Description { get; set; }
    public double WHTSalesAmount { get; set; }
    public double WHTValidationAmount { get; set; }

}