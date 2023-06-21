
namespace OMS.WMS.Domain.CaseManagement.Data.Repositories;

public interface ICaseManagementRepository : WMS.Data.Interfaces.IBaseService<Models.Entities.CRMCase>
{
    Task<List<Models.Entities.CRMCaseStatus>> GetCRMCaseStatuses(CancellationToken token = default);
    Task<List<Models.Entities.CRMCaseType>> GetCRMCaseTypes(CancellationToken token = default);
    
    Task<bool> Action(Guid id, Models.Entities.CRMCaseStatus newStatus);
}
