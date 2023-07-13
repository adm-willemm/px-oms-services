namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetAllCrmTeamMembersCommand : IRequest<List<CrmTeamMembersOutputModel>> 
{
    public Guid TeamId { get; set; }
    public GetAllCrmTeamMembersCommand(Guid teamId)
    {
        TeamId = teamId;
    }
} 
 