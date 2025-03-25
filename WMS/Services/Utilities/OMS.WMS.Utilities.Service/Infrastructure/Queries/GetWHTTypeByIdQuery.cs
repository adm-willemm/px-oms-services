namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetWHTTypeByIdQuery(int Id) : IRequest<OMSResponse>;
