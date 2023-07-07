using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Responses;
using System.Data;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCasesFilterCommandHandler : IRequestHandler<GetCasesFilterCommand, List<CrmCaseOutputModel>>
{
    private readonly IGetQuery _getQuery; 

    public GetCasesFilterCommandHandler(  
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<List<CrmCaseOutputModel>> Handle(GetCasesFilterCommand command, CancellationToken cancellationToken)
    {
         var multi = await _getQuery.GetMultipleAsync(StoredProcedureConstants.SP_GetCrmCaseByFilters, new
        {
            command.CaseFilterRequest.PageNumber,
            command.CaseFilterRequest.PageSize,
            command.CaseFilterRequest.CrmCaseStatusIds,
            command.CaseFilterRequest.CrmCaseCategoryIds,
            command.CaseFilterRequest.CrmRequestTypeIds
        }, commandType: CommandType.StoredProcedure);

        // Load main result set
        var (crmCases, 
            crmCaseAssignedToTeams,
            crmCaseAssignedToUsers,
            crmCaseDocuments,
            crmCaseNotes,
            crmCaseStatuses,
            crmCaseStatusChanges) =
                (
                    multi.Read<CrmCaseOutputModel>().ToList(),
                    multi.Read<CRMCaseAssignedToTeamModel>().ToList(),
                    multi.Read<CRMCaseAssignedToUserModel>().ToList(),
                    multi.Read<CRMCaseDocumentModel>().ToList(),
                    multi.Read<CRMCaseNoteModel>().ToList(),
                    multi.Read<CRMCaseStatusModel>().ToList(),
                    multi.Read<CRMCaseStatusChangeModel>().ToList()
                );

        var caseIds = new HashSet<Guid>(crmCases.Select(c => c.Id));

        var crmCase = new List<CrmCaseOutputModel>();

        foreach (var Id in caseIds) 
        {
            var newCases = crmCases.Where(a => a.Id == Id).ToList();

            crmCase.Add(
                    
                    new CrmCaseOutputModel
                    {
                        Id = Id,
                        IsActive = newCases.Select(a => a.IsActive).FirstOrDefault(),
                        CompanyId = newCases.Select(a => a.CompanyId).FirstOrDefault(),
                        Created = newCases.Select(a => a.Created).FirstOrDefault(),
                        CreatedBy = newCases.Select(a => a.CreatedBy).FirstOrDefault(),
                        CRMCaseStatusId = newCases.Select(a => a.CRMCaseStatusId).FirstOrDefault(),
                        CRMRequestTypeId = newCases.Select(a => a.CRMRequestTypeId).FirstOrDefault(),
                        CRMServiceCaseItemId = newCases.Select(a => a.CRMServiceCaseItemId).FirstOrDefault(),
                        CurrentStatusId = newCases.Select(a => a.CurrentStatusId).FirstOrDefault(),
                        Description = newCases.Select(a => a.Description).FirstOrDefault(),
                        CRMServiceTypeId = newCases.Select(a => a.CRMServiceTypeId).FirstOrDefault(),
                        CRMCaseCategoryId = newCases.Select(a => a.CRMCaseCategoryId).FirstOrDefault(),
                        MTTCLS = newCases.Select(a => a.MTTCLS).FirstOrDefault(),
                        MTTRES = newCases.Select(a => a.MTTRES).FirstOrDefault(),
                        MTTRSLV = newCases.Select(a => a.MTTRSLV).FirstOrDefault(),
                        MTTVRFY = newCases.Select(a => a.MTTVRFY).FirstOrDefault(),
                        ReferenceCRMCaseId = newCases.Select(a => a.ReferenceCRMCaseId).FirstOrDefault(),
                        ReferenceNo = newCases.Select(a => a.ReferenceNo).FirstOrDefault(),
                        CRMCaseAssignedToTeam = crmCaseAssignedToTeams.FirstOrDefault(u => u.CRMCaseId == Id),
                        CRMCaseAssignedToUser = crmCaseAssignedToUsers.FirstOrDefault(u => u.CRMCaseId == Id),
                        CRMCaseDocuments = crmCaseDocuments.Where(d => d.CRMCaseId == Id).ToList(),
                        CRMCaseNotes = crmCaseNotes.Where(n => n.CRMCaseId == Id).ToList(),
                        CRMCaseStatus = crmCaseStatuses.FirstOrDefault(s => s.CaseStatusId == newCases.Select(a => a.CRMCaseStatusId).FirstOrDefault()),
                        CRMCaseStatusChanges = crmCaseStatusChanges.Where(sc => sc.CRMCaseId == Id).ToList()
                    });
        }
        
        return command.CaseFilterRequest.SortBy == "Recent" 
            ? crmCase.OrderByDescending(a => a.Created).ToList()
            : crmCase.OrderBy(a => a.Created).ToList();
    }
}

