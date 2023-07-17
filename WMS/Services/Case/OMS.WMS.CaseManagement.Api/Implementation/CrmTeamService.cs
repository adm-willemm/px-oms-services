namespace OMS.WMS.CaseManagement.Api.Implementation;

public sealed class CrmTeamService : ICrmTeamService  
{
    private readonly IMediator _mediator;

    public CrmTeamService(IMediator mediator) 
    {
        _mediator = mediator;
    } 
     
    public async Task<List<CrmTeamOutputModel>?> GetCrmTeamByRegionIdAsync(Guid regionId) 
    { 
        var command = new GetCrmTeamByRegionIdCommand(regionId); 
        var crmTeam = await _mediator.Send(command);
        return crmTeam;  
    }

    public async Task<List<CrmTeamOutputModel>> GetAllCrmTeamAsync() 
    { 
        var command = new GetAllCrmTeamCommand();
        var crmTeam = await _mediator.Send(command);
        return crmTeam;
    }
     
    public async Task<List<CrmTeamMembersOutputModel>> GetAllCrmTeamMembersByTeamIdAsync(Guid teamId) 
    {
        var command = new GetAllCrmTeamMembersCommand(teamId);
        var crmTeam = await _mediator.Send(command);
        return crmTeam;
    }
}