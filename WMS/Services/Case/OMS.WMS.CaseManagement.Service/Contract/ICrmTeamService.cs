namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICrmTeamService
{
    Task<OMSResponse> GetCrmTeamByRegionIdAsync(Guid regionId);
    Task<OMSResponse> GetAllCrmTeamAsync();
    Task<OMSResponse> GetAllCrmTeamMembersByTeamIdAsync(Guid teamId);

    Task<SpResponse> AddCrmTeamAsync(CRMTeam crmTeam);

    Task<SpResponse> UpdateCrmTeamAsync(CRMTeam crmTeam);

    Task<SpResponse> DeleteCrmTeamAsync(CRMTeam crmTeam);

    Task<CRMTeam?> GetCrmTeamByIdAsync(Guid teamId);
    Task<CRMTeam?> GetCrmTeamByNameAsync(string teamName);

    Task<SpResponse> AssignUserToCrmTeamAsync(Guid crmTeamId, Guid teamMemberId);
    Task<SpResponse> RemoveUserFromCrmTeamAsync(Guid crmTeamId, Guid teamMemberId);

    Task<bool> GetCheckIfUserIsATeamMemberAsync(Guid crmTeamId, Guid teamMemberId);

    Task<IEnumerable<Person>> GetCRMTeamMembersByTeamIdAsync(Guid teamId);

    Task<IEnumerable<CRMTeam>> GetCRMTeamsAsync();
}
