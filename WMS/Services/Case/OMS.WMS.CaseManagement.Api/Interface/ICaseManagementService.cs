using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.CaseManagement.Api.Request;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;

namespace OMS.WMS.CaseManagement.Api.Interface;

public interface ICaseManagementService
{ 
    Task<Guid> CreateCaseAsync(CreateCaseInputModel model);
    Task<bool> UpdateCaseAsync(UpdateCaseInputModel model);
    Task<bool> ActionCaseStatusAsync(ActionCaseStatusInputModel model);     
    Task<bool> DeleteCaseAsync(DeleteCaseInputModel model);
    Task<PagedList<CRMCase>> GetCasesByFilterAsync(CaseFilterRequest model);
    Task<CRMCase> GetCaseByIdAsync(string caseId);
}
