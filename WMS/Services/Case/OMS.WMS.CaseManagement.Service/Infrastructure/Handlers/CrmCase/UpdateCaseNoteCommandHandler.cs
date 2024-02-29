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

        var existingCaseNote = await _crmCaseNoteService.GetCaseNoteByIdAsync(command.UpdateCaseNoteInputModel.NoteId);

        if (existingCaseNote.IsNotNull())
        {
            var created = existingCaseNote.Created;
            var createdBy = existingCaseNote.CreatedBy;

            var mappedCaseNote = command.UpdateCaseNoteInputModel.Adapt(existingCaseNote);

            mappedCaseNote.Created = created;
            mappedCaseNote.CreatedBy = createdBy;
            mappedCaseNote.Modified = DateTimeOffset.Now;

            operation = await _crmCaseNoteService.UpdateCaseNoteAsync(mappedCaseNote);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

