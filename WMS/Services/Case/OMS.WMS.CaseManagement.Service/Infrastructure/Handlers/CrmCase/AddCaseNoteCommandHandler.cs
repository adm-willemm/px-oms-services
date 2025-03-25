namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class AddCaseNoteCommandHandler : IRequestHandler<AddCaseNoteCommand, OMSResponse>
{
    private readonly ICrmCaseNoteService _crmCaseNoteService;

    public AddCaseNoteCommandHandler(ICrmCaseNoteService crmCaseNoteService)
    {
        _crmCaseNoteService = crmCaseNoteService;
    }

    public async Task<OMSResponse> Handle(AddCaseNoteCommand command, CancellationToken cancellationToken)
    {
        command.AddCaseNoteInputModel.Created = DateTimeOffset.Now;
        command.AddCaseNoteInputModel.Modified = DateTimeOffset.Now;
        var operation = await _crmCaseNoteService.AddCaseNoteAsync(command.AddCaseNoteInputModel.Adapt<CRMCaseNote>());
        return OMSResponse.CreateResponse(operation);
    }
}

