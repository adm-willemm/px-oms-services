namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICrmTeamService
{
    Task<OMSResponse> GetCrmTeamByRegionIdAsync(Guid regionId);
    Task<OMSResponse> GetAllCrmTeamAsync();
    Task<OMSResponse> GetAllCrmTeamMembersByTeamIdAsync(Guid teamId);
    Task<OMSResponse> GetAllCrmUsersByCompanyIdAsync(Guid companyId);
}
