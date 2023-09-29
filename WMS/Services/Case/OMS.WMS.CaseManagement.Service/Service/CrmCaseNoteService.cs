using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmCaseNoteService : ICrmCaseNoteService 
{
    private readonly IRepositoryService<CRMCaseNote> _caseNoteRepository;

    public CrmCaseNoteService(IRepositoryService<CRMCaseNote> caseNoteRepository)
    {
        _caseNoteRepository = caseNoteRepository;
    }

    #region Case Note

    public async Task<SpResponse> AddCaseNoteAsync(CRMCaseNote crmCaseNote)
    {
        var result = await _caseNoteRepository.CreateAsync(crmCaseNote);
        return result.GetSpCreateResponse<CRMCaseNote>();
    }

    public async Task<SpResponse> UpdateCaseNoteAsync(CRMCaseNote crmCaseNote)
    {
        var result = await _caseNoteRepository.UpdateEntityAsync(crmCaseNote);
        return result.GetSpUpdateResponse<CRMCaseNote>();
    }
    public async Task<SpResponse> DeleteCaseNoteAsync(CRMCaseNote crmCaseNote)
    {
        var result = await _caseNoteRepository.UpdateEntityAsync(crmCaseNote);
        return result.GetSpDeleteResponse<CRMCaseNote>();
    }

    public async Task<CRMCaseNote?> GetCaseNoteByIdAsync(Guid noteId) 
    {
        var data = await _caseNoteRepository.GetSingleAsync(x => x.IsActive && !x.IsDeleted && x.Id == noteId, true);
        return data;
    }    
    
    public async Task<IEnumerable<CRMCaseNote?>> GetCaseNotesByCaseIdAsync(Guid caseId)  
    {
        var data = await _caseNoteRepository.GetAllAsync(x => x.IsActive && !x.IsDeleted && x.CRMCaseId == caseId);
        return data;
    }

    #endregion
}