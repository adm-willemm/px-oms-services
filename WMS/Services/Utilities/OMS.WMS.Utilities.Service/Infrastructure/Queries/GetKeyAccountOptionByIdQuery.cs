namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetKeyAccountOptionByIdQuery(int Id) : IRequest<OMSResponse>;
