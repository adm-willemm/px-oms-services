
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCRMCaseClassificationReporterTypeChannelCommand(BuildingBlocks.Domain.Models.CRMCaseClassificationReporterTypeChannelDto model) : IRequest<OMSResponse> { }