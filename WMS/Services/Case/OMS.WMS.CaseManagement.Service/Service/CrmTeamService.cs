using BuildingBlocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmTeamService : ICrmTeamService
{
    private readonly IMediator _mediator;

    private readonly IRepositoryService<CRMTeam> _caseCrmTeamRepository;
    private readonly OMSWMSDbContext _context;
    public CrmTeamService(IMediator mediator, 
        IRepositoryService<CRMTeam> caseCrmTeamRepository, OMSWMSDbContext context)
    {
        _mediator = mediator;
        _caseCrmTeamRepository = caseCrmTeamRepository;
        _context = context;
    }

    public async Task<OMSResponse> GetCrmTeamByRegionIdAsync(Guid regionId)
    {
        return await _mediator.Send(new GetCrmTeamByRegionIdQuery(regionId));
    }

    public async Task<OMSResponse> GetAllCrmTeamAsync()
    {
        return await _mediator.Send(new GetAllCrmTeamQuery());
    }

    public async Task<OMSResponse> GetAllCrmTeamMembersByTeamIdAsync(Guid teamId)
    {
        return await _mediator.Send(new GetAllCrmTeamMembersQuery(teamId));
    }
    public async Task<CRMTeam> AddCrmTeamAsync(CRMTeam crmTeam)
    {
        //var result = await _caseCrmTeamRepository.CreateAsync(crmTeam);
        //return result.GetSpCreateResponse<CRMTeam>();

        if (crmTeam == null)
            throw new ArgumentNullException(nameof(crmTeam));

        await _context.CRMTeams.AddAsync(crmTeam);

        await _context.SaveChangesAsync();

        return crmTeam;
    }

    public async Task<SpResponse> UpdateCrmTeamAsync(CRMTeam crmTeam)
    {
        var result = await _caseCrmTeamRepository.UpdateEntityAsync(crmTeam);
        return result.GetSpUpdateResponse<CRMTeam>();
    }

    public async Task<SpResponse> DeleteCrmTeamAsync(CRMTeam crmTeam)
    {
        var result = await _caseCrmTeamRepository.UpdateEntityAsync(crmTeam);
        return result.GetSpDeleteResponse<CRMCaseNote>();
    }

    public async Task<CRMTeam?> GetCrmTeamByIdAsync(Guid teamId)
    {
        var data = await _caseCrmTeamRepository.GetSingleAsync(x => x.IsActive && !x.IsDeleted && x.Id == teamId);
        return data;
    }

    public async Task<CRMTeam?> GetCrmTeamByNameAsync(string teamName)
    {
        var data = await _caseCrmTeamRepository.GetSingleAsync(x => x.IsActive && !x.IsDeleted && x.Description == teamName);
        return data;
    }

    public async Task<SpResponse> AssignUserToCrmTeamAsync(Guid crmTeamId, Guid teamMemberId)
    {
        int countOfSavedEntities = 0;

        var team = await _context.CRMTeams.FirstOrDefaultAsync(c => c.Id == crmTeamId);
        var teamMember = await _context.People.FirstOrDefaultAsync(c => c.Id == teamMemberId);

        if (team != null)
        {
            if (teamMember != null)
            {
                team.People.Add(teamMember);
                countOfSavedEntities = await _context.SaveChangesAsync();
            }

        }
        return countOfSavedEntities.GetSpCreateResponse<CRMTeam>();
    }

    public async Task<SpResponse> RemoveUserFromCrmTeamAsync(Guid crmTeamId, Guid teamMemberId)
    {
        int countOfSavedEntities = 0;

        var team = await _context.CRMTeams.FirstOrDefaultAsync(c => c.Id == crmTeamId);
        var teamMember = await _context.People.FirstOrDefaultAsync(c => c.Id == teamMemberId);

        if (team != null)
        {
            if (teamMember != null)
            {
                team.People.Remove(teamMember);
                countOfSavedEntities = await _context.SaveChangesAsync();
            }

        }
        return countOfSavedEntities.GetSpCreateResponse<CRMTeam>();
    }

    public async Task<bool> GetCheckIfUserIsATeamMemberAsync(Guid crmTeamId, Guid teamMemberId)
    {
        bool isTeamMember = false;
        var team = await _context.CRMTeams.Include(c => c.People).FirstOrDefaultAsync(c => c.Id == crmTeamId);
        var teamMember = await _context.People.FirstOrDefaultAsync(c => c.Id == teamMemberId);

        if (team != null)
        {
            if (teamMember != null)
            {
                isTeamMember = team.People.Contains(teamMember);
            }

        }
        return isTeamMember;
    }

    public async Task<IEnumerable<Person>> GetCRMTeamMembersByTeamIdAsync(Guid teamId)
    {
        var team = await _context.CRMTeams.Include(c => c.People).FirstOrDefaultAsync(c => c.Id == teamId);
        return team.People.ToList();
    }

    public async Task<IEnumerable<CRMTeam>> GetCRMTeamsAsync()
    {
        var teams = await _context.CRMTeams.AsNoTracking().Where(c=> c.IsActive).Include(c => c.People).ToListAsync();
        return teams;
    }

}