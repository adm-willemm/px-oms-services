namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class UpdateCaseNoteCommandHandler : IRequestHandler<UpdateCaseNoteCommand, OMSResponse>
{
    private readonly ICrmCaseNoteService _crmCaseNoteService;

    public UpdateCaseNoteCommandHandler(ICrmCaseNoteService crmCaseNoteService)
    {
        _crmCaseNoteService = crmCaseNoteService;
    }

    public async Task<OMSResponse> Handle(UpdateCaseNoteCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingCaseNote = context.Items["crmCaseNote"];

        if (existingCaseNote.IsNotNull())
        {
            var mappedCaseNote = command.UpdateCaseNoteInputModel.Adapt((CRMCaseNote)existingCaseNote);

            mappedCaseNote.Modified = DateTimeOffset.Now;

            operation = await _crmCaseNoteService.UpdateCaseNoteAsync(mappedCaseNote);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

