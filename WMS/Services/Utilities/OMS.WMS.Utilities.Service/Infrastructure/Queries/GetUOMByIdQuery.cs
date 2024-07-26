namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetUOMByIdQuery(int Id) : IRequest<OMSResponse>;
