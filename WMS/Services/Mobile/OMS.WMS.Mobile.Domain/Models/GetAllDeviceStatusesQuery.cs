

using MediatR;

namespace OMS.WMS.Mobile.Domain.Models;

public record GetAllDeviceStatusesQuery() : IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
