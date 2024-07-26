namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetAddressTypeByIdQuery(int Id) : IRequest<OMSResponse>;
