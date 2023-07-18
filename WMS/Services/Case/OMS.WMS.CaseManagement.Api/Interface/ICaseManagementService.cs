using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Interface;

public interface ICaseManagementService
{ 
    Task<CaseDetailsCreationOutputModel> CreateCaseDetailsAsync(CreateCaseDetailsInputModel model);
    Task<OMSResponse> CreateCaseAsync(CreateCaseInputModel model);
    Task<OMSResponse> UpdateCaseAsync(UpdateCaseInputModel model);
    Task<OMSResponse> ActionCaseStatusAsync(ActionCaseStatusInputModel model);
    Task<OMSResponse> DeleteCaseAsync(DeleteCaseInputModel model);
    Task<CrmOutputPaginatedData> GetCasesByFilterAsync(GetCaseByFiltersInputModel model);
    Task<OMSResponse> GetCaseByIdAsync(string caseId);
}
