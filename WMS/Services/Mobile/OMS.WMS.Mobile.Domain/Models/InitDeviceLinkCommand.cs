
using MediatR;

namespace OMS.WMS.Mobile.Domain.Models;

public record InitDeviceLinkCommand(Guid pid) : IRequest<BuildingBlocks.Domain.Models.PersonDeviceDto> { }

