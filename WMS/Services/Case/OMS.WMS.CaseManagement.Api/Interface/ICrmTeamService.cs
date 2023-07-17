namespace OMS.WMS.CaseManagement.Api.Interface;

public interface ICrmTeamService  
{
    Task<List<CrmTeamOutputModel>?> GetCrmTeamByRegionIdAsync(Guid regionId);
    Task<List<CrmTeamOutputModel>> GetAllCrmTeamAsync();
    Task<List<CrmTeamMembersOutputModel>> GetAllCrmTeamMembersByTeamIdAsync(Guid teamId);
} 
