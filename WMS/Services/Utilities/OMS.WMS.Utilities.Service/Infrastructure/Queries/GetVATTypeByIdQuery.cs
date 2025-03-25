namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetVATTypeByIdQuery(int Id) : IRequest<OMSResponse>;
