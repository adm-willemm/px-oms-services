namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetProvinceByIdQuery(int Id) : IRequest<OMSResponse>;
