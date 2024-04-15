namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class UpdateCrmTeamCommandHandler : IRequestHandler<UpdateCrmTeamCommand, OMSResponse>
{
    private readonly ICrmTeamService _crmTeamService;

    public UpdateCrmTeamCommandHandler(ICrmTeamService crmTeamService)
    {
        _crmTeamService = crmTeamService;
    }

    public async Task<OMSResponse> Handle(UpdateCrmTeamCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();

        var existingCrmTeam = await _crmTeamService.GetCrmTeamByIdAsync(command.UpdateCrmTeamInputModel.Id);

        if (existingCrmTeam.IsNotNull())
        {
            var created = existingCrmTeam.Created;
            var createdBy = existingCrmTeam.CreatedBy;

            var mappedCrmTeam = command.UpdateCrmTeamInputModel.Adapt(existingCrmTeam);

            mappedCrmTeam.Created = created;
            mappedCrmTeam.CreatedBy = createdBy;
            mappedCrmTeam.Modified = DateTimeOffset.Now;

            operation = await _crmTeamService.UpdateCrmTeamAsync(mappedCrmTeam);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

