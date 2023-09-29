using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.CaseManagement.Service.Contract
{
    public interface ICrmCaseNoteService
    {
        Task<SpResponse> AddCaseNoteAsync(CRMCaseNote crmCaseNote);
        Task<SpResponse> DeleteCaseNoteAsync(CRMCaseNote crmCaseNote);
        Task<CRMCaseNote?> GetCaseNoteByIdAsync(Guid noteId);
        Task<IEnumerable<CRMCaseNote?>> GetCaseNotesByCaseIdAsync(Guid caseId);
        Task<SpResponse> UpdateCaseNoteAsync(CRMCaseNote crmCaseNote);
    }
}