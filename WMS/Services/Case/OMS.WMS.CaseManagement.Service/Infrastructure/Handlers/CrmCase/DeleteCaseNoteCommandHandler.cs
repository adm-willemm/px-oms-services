namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class DeleteCaseNoteCommandHandler : IRequestHandler<DeleteCaseNoteCommand, OMSResponse>
{
    private readonly ICrmCaseNoteService _crmCaseNoteService;

    public DeleteCaseNoteCommandHandler(ICrmCaseNoteService crmCaseNoteService)
    {
        _crmCaseNoteService = crmCaseNoteService;
    }

    public async Task<OMSResponse> Handle(DeleteCaseNoteCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingCaseNote = context.Items["crmCaseNote"];

        if (existingCaseNote.IsNotNull())
        {
            var crmCaseNote = (CRMCaseNote)existingCaseNote;  
            crmCaseNote.IsDeleted = true;
            operation = await _crmCaseNoteService.UpdateCaseNoteAsync(crmCaseNote);
        }
        return OMSResponse.DeleteResponse(operation);
    }
}

