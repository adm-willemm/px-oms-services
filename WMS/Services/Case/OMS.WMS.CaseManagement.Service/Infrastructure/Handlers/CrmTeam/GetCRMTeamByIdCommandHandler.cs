namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmTeam;

public class GetCRMTeamByIdCommandHandler : IRequestHandler<GetCRMTeamByIdQuery, OMSResponse>
{
    private readonly ICrmTeamService _crmTeamService;

    public GetCRMTeamByIdCommandHandler(
                        ICrmTeamService crmTeamService)
    {
        _crmTeamService = crmTeamService;
    }

    public async Task<OMSResponse> Handle(GetCRMTeamByIdQuery command, CancellationToken cancellationToken)
    {
        var crmTeam = await _crmTeamService.GetCrmTeamByIdAsync(command.TeamId);
        return OMSResponse.CustomExistsResponse(crmTeam, "CRM Team record");
    }
}

