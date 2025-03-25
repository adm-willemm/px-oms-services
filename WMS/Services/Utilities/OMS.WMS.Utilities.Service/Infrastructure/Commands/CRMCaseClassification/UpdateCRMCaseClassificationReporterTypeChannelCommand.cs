
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCRMCaseClassificationReporterTypeChannelCommand(BuildingBlocks.Domain.Models.CRMCaseClassificationReporterTypeChannelDto model) : IRequest<OMSResponse>;