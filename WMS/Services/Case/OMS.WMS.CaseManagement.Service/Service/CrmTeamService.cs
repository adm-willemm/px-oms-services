namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmTeamService : ICrmTeamService
{
    private readonly IMediator _mediator;

    public CrmTeamService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<OMSResponse> GetCrmTeamByRegionIdAsync(Guid regionId)
    {
        return await _mediator.Send(new GetCrmTeamByRegionIdQuery(regionId));
    }

    public async Task<OMSResponse> GetAllCrmTeamAsync()
    {
        return await _mediator.Send(new GetAllCrmTeamQuery());
    }

    public async Task<OMSResponse> GetAllCrmUsersByCompanyIdAsync(Guid companyId)
    {
        return await _mediator.Send(new GetAllCrmUsersByCompanyIdQuery(companyId));
    }

    public async Task<OMSResponse> GetAllCrmTeamMembersByTeamIdAsync(Guid teamId)
    {
        return await _mediator.Send(new GetAllCrmTeamMembersQuery(teamId));
    }
}