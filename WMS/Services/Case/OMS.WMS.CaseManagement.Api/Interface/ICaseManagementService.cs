using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Interface;

public interface ICaseManagementService
{
    Task<BaseApiResponse<Guid>> CreateCaseAsync(CreateCaseInputModel model);
    Task<BaseApiResponse<bool>> UpdateCaseAsync(UpdateCaseInputModel model);
    Task<BaseApiResponse<bool>> ActionCaseStatusAsync(ActionCaseStatusInputModel model);
    Task<BaseApiResponse<bool>> DeleteCaseAsync(DeleteCaseInputModel model);
    Task<PagedList<CrmCaseOutputModel>> GetCasesByFilterAsync(GetCaseByFiltersInputModel model);
    Task<CrmCaseOutputModel> GetCaseByIdAsync(string caseId);
}
