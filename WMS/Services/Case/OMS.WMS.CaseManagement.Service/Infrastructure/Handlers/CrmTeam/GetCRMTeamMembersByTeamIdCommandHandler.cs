namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmTeam;

public class GetCRMTeamMembersByTeamIdCommandHandler : IRequestHandler<GetCRMTeamMembersByTeamIdQuery, OMSResponse>
{
    private readonly ICrmTeamService _crmTeamService;

    public GetCRMTeamMembersByTeamIdCommandHandler(
                        ICrmTeamService crmTeamService)
    {
        _crmTeamService = crmTeamService;
    }

    public async Task<OMSResponse> Handle(GetCRMTeamMembersByTeamIdQuery command, CancellationToken cancellationToken)
    {
        var crmTeamMembers = await _crmTeamService.GetCRMTeamMembersByTeamIdAsync(command.TeamId);
        return OMSResponse.CustomExistsResponse(crmTeamMembers, "CRM Team Members");
    }
}

