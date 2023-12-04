
using MediatR;

namespace OMS.WMS.Mobile.Domain.Models;

public record CompleteLinkCommand(CompleteLinkRequest request) : IRequest<bool> { }
