namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetDesignationByIdQuery(int Id) : IRequest<OMSResponse>;
