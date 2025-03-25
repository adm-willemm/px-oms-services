namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCountryByIdQuery(int Id) : IRequest<OMSResponse>;
