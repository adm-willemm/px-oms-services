
namespace OMS.WMS.Company.Service.Command.Retailer;

public record UpdateRetailerProfileCommand(BuildingBlocks.Domain.Models.RetailerProfileDto model) : IRequest<OMSResponse>;