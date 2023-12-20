

using MediatR;

namespace OMS.WMS.Mobile.Domain.Models;

public record GetWarehouseByPersonIdQuery(Guid personId) : IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
