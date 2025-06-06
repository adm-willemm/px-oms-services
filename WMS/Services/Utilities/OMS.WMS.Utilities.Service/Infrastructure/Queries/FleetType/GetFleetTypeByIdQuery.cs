namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetFleetTypeByIdQuery(int Id) : IRequest<OMSResponse>;
