namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetVehicleStatusByIdQuery(int Id) : IRequest<OMSResponse>;
