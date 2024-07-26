namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetJobCardTypeByIdQuery(int Id) : IRequest<OMSResponse>;
