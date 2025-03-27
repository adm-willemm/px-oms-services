namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetFuelTypeByIdQuery(int Id) : IRequest<OMSResponse>;
