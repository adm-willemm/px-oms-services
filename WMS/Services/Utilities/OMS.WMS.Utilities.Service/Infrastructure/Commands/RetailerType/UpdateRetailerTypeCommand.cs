
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateRetailerTypeCommand(BuildingBlocks.Domain.Models.RetailerTypeDto model) : IRequest<OMSResponse>;