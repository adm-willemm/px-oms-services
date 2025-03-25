
using MediatR;

namespace OMS.WMS.Mobile.Domain.Models;

public record InitDeviceLinkCommand(InitDeviceLinkRequest request) : IRequest<PersonDeviceModel> { }

