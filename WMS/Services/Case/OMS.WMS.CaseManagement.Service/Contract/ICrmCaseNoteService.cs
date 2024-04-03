namespace OMS.WMS.CaseManagement.Service.Contract
{
    public interface ICrmCaseNoteService
    {
        Task<SpResponse> AddCaseNoteAsync(CRMCaseNote crmCaseNote);
        Task<SpResponse> DeleteCaseNoteAsync(CRMCaseNote crmCaseNote);
        Task<CRMCaseNote?> GetCaseNoteByIdAsync(Guid noteId);
        Task<IEnumerable<CrmCaseNoteOutputWithPersonModel?>> GetCaseNotesByCaseIdAsync(Guid caseId);
        Task<SpResponse> UpdateCaseNoteAsync(CRMCaseNote crmCaseNote);
    }
}