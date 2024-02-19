
namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetPersonAccessListQuery(BuildingBlocks.Domain.Models.Request.GetPersonAccessListRequest request, CancellationToken token = default) : IRequest<OMSResponse> { }
