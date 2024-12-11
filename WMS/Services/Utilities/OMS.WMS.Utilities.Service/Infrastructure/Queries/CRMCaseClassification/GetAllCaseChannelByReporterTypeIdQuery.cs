namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetAllCaseChannelByReporterTypeIdQuery(int ReporterTypeId) : IRequest<OMSResponse>;
