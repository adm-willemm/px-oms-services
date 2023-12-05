
namespace OMS.WMS.Company.Service.Command.Retailer;

public record CreateRetailerCommand(BuildingBlocks.Domain.Models.RetailerProfileDto model) : IRequest<OMSResponse> { }