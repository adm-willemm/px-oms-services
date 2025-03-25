

using BuildingBlocks.Domain.Constants;
using IdentityServer4.Models;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class ModifyPersonAccessHandler : IRequestHandler<ModifyPersonAccessCommand, OMSResponse>
{
    private readonly Services.IPersonAccessService _personAccessService;
    public ModifyPersonAccessHandler(Services.IPersonAccessService personAccessSvc)
    {
        _personAccessService = personAccessSvc;
    }

    public async Task<OMSResponse> Handle(ModifyPersonAccessCommand command, CancellationToken token)
    {
        var result = await _personAccessService.ModifyPersonAccessAsync(command.request, token);
        return new OMSResponse
                        {
                            Status = result,
                            ResponseCode = ApiStatusConstants.OK,
                            ResponseMessage = result ? "Access modified successfully!" : "Access modification failed, with unspecified result!"
        };
    }
}
