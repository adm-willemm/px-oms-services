using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmTeam;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmTeam;

public class GetCRMTeamsCommandHandler : IRequestHandler<GetCrmTeamsQuery, OMSResponse>
{
    private readonly ICrmTeamService _crmTeamService;

    public GetCRMTeamsCommandHandler(
                        ICrmTeamService crmTeamService)
    {
        _crmTeamService = crmTeamService;
    }

    public async Task<OMSResponse> Handle(GetCrmTeamsQuery command, CancellationToken cancellationToken)
    {
        var crmTeamWithMembers = await _crmTeamService.GetCRMTeamsAsync();
        return OMSResponse.CustomExistsResponse(crmTeamWithMembers, "CRM Teams with Team Members");
    }
}

