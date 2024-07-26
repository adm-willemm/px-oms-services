
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateRetailerTypeCommand(BuildingBlocks.Domain.Models.RetailerTypeDto model) : IRequest<OMSResponse> { }