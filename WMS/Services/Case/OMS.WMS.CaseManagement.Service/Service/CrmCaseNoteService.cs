using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using System.Collections.Generic;

namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmCaseNoteService : ICrmCaseNoteService
{
    private readonly IRepositoryService<CRMCaseNote> _caseNoteRepository;
    private readonly OMSWMSDbContext _context;

    public CrmCaseNoteService(IRepositoryService<CRMCaseNote> caseNoteRepository,
         OMSWMSDbContext context)
    {
        _caseNoteRepository = caseNoteRepository;
        _context = context;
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
        var data = await _caseNoteRepository.GetSingleAsync(x => x.IsActive && !x.IsDeleted && x.Id == noteId);
        return data;
    }

    public async Task<IEnumerable<CrmCaseNoteOutputWithPersonModel?>> GetCaseNotesByCaseIdAsync(Guid caseId)
    {
        var data = await (from crmNote in _context.CRMCaseNotes
                            join per in _context.People on crmNote.CreatedBy equals per.ids_usr_sub into tmp
                            from s in tmp.DefaultIfEmpty()
                            where crmNote.IsActive && crmNote.CRMCaseId == caseId
                            orderby crmNote.Created descending
                            select new CrmCaseNoteOutputWithPersonModel
                            {
                                NoteId = crmNote.Id,
                                Note = crmNote.Description,
                                Created = crmNote.Created,
                                Person = s
                            }
                    ).ToListAsync();

        return data;
    }

    #endregion
}