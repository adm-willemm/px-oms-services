
using MediatR;

namespace OMS.WMS.Mobile.Domain.Models;

public record GetDevicesQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, GetDevicesFilter filter) : IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
