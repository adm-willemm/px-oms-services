namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetTellerTypeByIdQuery(int Id) : IRequest<OMSResponse>;
