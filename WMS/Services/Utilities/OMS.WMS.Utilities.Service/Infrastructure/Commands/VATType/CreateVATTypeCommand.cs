
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateVATTypeCommand(BuildingBlocks.Domain.Models.VATTypeDto model) : IRequest<OMSResponse> { }