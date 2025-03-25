namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCRMCaseClassificationReporterTypeChannelByReporterTypeIdAndChannelIdQuery(int ReporterTypeId, int ChannelId) : IRequest<OMSResponse>;
