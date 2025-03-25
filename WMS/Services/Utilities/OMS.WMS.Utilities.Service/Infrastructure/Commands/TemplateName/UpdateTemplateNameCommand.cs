
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateTemplateNameCommand(BuildingBlocks.Domain.Models.TemplateNameDto model) : IRequest<OMSResponse>;