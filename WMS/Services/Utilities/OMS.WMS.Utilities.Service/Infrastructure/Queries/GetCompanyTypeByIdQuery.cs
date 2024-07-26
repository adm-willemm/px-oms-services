namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCompanyTypeByIdQuery(int Id) : IRequest<OMSResponse>;
