
namespace OMS.WMS.Company.Service.Command.Retailer;

public record UpdateTellerCommand(BuildingBlocks.Domain.Models.RetailerTellerDto model) : IRequest<OMSResponse>;