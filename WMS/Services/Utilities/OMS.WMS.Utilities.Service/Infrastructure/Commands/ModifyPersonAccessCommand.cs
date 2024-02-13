
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record ModifyPersonAccessCommand(Models.PersonAccessModifyRequest request, CancellationToken token = default) : IRequest<OMSResponse> { }
