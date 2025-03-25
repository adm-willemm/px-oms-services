namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetAllActiveCaseChannelByReporterTypeIdQuery(int ReporterTypeId) : IRequest<OMSResponse>;
