

using MediatR;

namespace OMS.WMS.Mobile.Domain.Models;

public record GetDeviceByIdQuery(Guid DeviceId) : IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
