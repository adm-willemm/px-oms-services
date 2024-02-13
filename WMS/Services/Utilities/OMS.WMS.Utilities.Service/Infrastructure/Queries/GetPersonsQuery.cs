
namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetPersonsQuery(BuildingBlocks.Domain.Models.Request.GetPersonsRequest request, CancellationToken token = default) : IRequest<OMSResponse> { }
