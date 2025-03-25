
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateWHTTypeCommand(BuildingBlocks.Domain.Models.WHTTypeDto model) : IRequest<OMSResponse> { }