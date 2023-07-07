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

        foreach (var crmCase in crmCases)
        {
            crmCase.CRMCaseAssignedToTeam = crmCaseAssignedToTeams.FirstOrDefault(t => t.CRMCaseId == crmCase.Id);
            crmCase.CRMCaseAssignedToUser = crmCaseAssignedToUsers.FirstOrDefault(u => u.CRMCaseId == crmCase.Id);
            crmCase.CRMCaseDocuments = crmCaseDocuments.Where(d => d.CRMCaseId == crmCase.Id).ToList();
            crmCase.CRMCaseNotes = crmCaseNotes.Where(n => n.CRMCaseId == crmCase.Id).ToList();
            crmCase.CRMCaseStatus = crmCaseStatuses.SingleOrDefault(s => s.CaseStatusId == crmCase.CRMCaseStatusId);
            crmCase.CRMCaseStatusChanges = crmCaseStatusChanges.Where(sc => sc.CRMCaseId == crmCase.Id).ToList();
        }

        return crmCases.ToList();
    }
}

