namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetWHTClassByIdQuery(int Id) : IRequest<OMSResponse>;
