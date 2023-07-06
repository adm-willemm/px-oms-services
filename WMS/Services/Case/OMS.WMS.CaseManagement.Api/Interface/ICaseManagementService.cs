using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.CaseManagement.Api.Request;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;
using OMS.WMS.CaseManagement.Api.Responses;

namespace OMS.WMS.CaseManagement.Api.Interface;

public interface ICaseManagementService
{
    Task<BaseApiResponse<Guid>> CreateCaseAsync(CreateCaseInputModel model);
    Task<BaseApiResponse<bool>> UpdateCaseAsync(UpdateCaseInputModel model);
    Task<BaseApiResponse<bool>> ActionCaseStatusAsync(ActionCaseStatusInputModel model);     
    Task<BaseApiResponse<bool>> DeleteCaseAsync(DeleteCaseInputModel model);
    Task<BaseApiResponse<PagedList<CRMCase>>> GetCasesByFilterAsync(CaseFilterRequest model);
    Task<BaseApiResponse<CrmCaseOutputModel>> GetCaseByIdAsync(string caseId);
}
