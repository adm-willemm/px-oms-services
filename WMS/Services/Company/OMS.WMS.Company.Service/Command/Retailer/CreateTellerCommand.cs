
namespace OMS.WMS.Company.Service.Command.Retailer;

public record CreateTellerCommand(BuildingBlocks.Domain.Models.RetailerTellerDto model) : IRequest<OMSResponse> { }