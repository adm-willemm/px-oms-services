

namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdatePersonSubCommand(BuildingBlocks.Domain.Models.Request.UpdatePersonSubRequest request, CancellationToken token = default) : IRequest<bool> { }

