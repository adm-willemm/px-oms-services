using BuildingBlocks.Domain.Entities.CaseEntities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

public interface ICaseManagementRepository : IBaseService<CRMCase>
{
    Task<List<CRMCaseStatus>> GetCRMCaseStatuses(CancellationToken token = default);

    Task<bool> Action(Guid id, CRMCaseStatus newStatus);
}
