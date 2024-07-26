namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetRetailerTypeByIdQuery(int Id) : IRequest<OMSResponse>;
