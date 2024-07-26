namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetApprovalTypeByIdQuery(int Id) : IRequest<OMSResponse>;
