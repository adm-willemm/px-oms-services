namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetDistrictByIdQuery(int Id) : IRequest<OMSResponse>;
