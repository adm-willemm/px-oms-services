namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetProductClassByIdQuery(int Id) : IRequest<OMSResponse>;
