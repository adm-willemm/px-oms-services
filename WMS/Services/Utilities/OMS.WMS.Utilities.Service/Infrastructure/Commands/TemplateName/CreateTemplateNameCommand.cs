
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateTemplateNameCommand(BuildingBlocks.Domain.Models.TemplateNameDto model) : IRequest<OMSResponse> { }