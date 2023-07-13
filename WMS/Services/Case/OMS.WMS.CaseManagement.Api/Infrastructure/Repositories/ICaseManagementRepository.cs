using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

public interface ICaseManagementRepository : IBaseService<CRMCase>
{
    Task<List<CRMCaseStatus>> GetCRMCaseStatuses(CancellationToken token = default);
    Task<PagedList<CRMCase>> GetCRMCaseByFiltersAsync(GetCaseByFiltersInputModel filterRequest);

    Task<bool> Action(Guid id, CRMCaseStatus newStatus);
}
