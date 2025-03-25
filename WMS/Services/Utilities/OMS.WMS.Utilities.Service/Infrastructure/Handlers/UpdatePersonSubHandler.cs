

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdatePersonSubHandler : IRequestHandler<UpdatePersonSubCommand, bool>
{
    private readonly Services.IPersonAccessService _personAccessService;
    public UpdatePersonSubHandler(Services.IPersonAccessService personAccessSvc)
    {
        _personAccessService = personAccessSvc;
    }

    public Task<bool> Handle(UpdatePersonSubCommand command, CancellationToken cancellationToken)
    {
        return _personAccessService.UpdatePersonSub(command.request);
    }
}
