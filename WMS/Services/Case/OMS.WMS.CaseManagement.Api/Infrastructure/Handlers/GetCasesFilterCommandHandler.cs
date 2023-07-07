using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Responses;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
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

    //public async Task<PagedList<CRMCase>> Handle(GetCasesFilterCommand command, CancellationToken cancellationToken)
    //{
    //    return await _repository.GetCRMCaseByFiltersAsync(command.CaseFilterRequest);
    //}
     
    //public async Task<List<CrmCaseOutputModel>> Handle(GetCasesFilterCommand command, CancellationToken cancellationToken)
    //{
    //    var caseModel = await _getQuery.GetAllAsync<CrmCaseOutputModel>("GetCrmCaseData", new
    //    {
    //        command.CaseFilterRequest.PageNumber,
    //        command.CaseFilterRequest.PageSize,
    //        command.CaseFilterRequest.CrmCaseStatusIds,  
    //        command.CaseFilterRequest.CrmCaseCategoryIds,
    //        command.CaseFilterRequest.CrmRequestTypeIds
    //    });

    //    return caseModel.ToList();
    //}    
    
    public async Task<List<CrmCaseOutputModel>> Handle(GetCasesFilterCommand command, CancellationToken cancellationToken)
    {
         var multi = await _getQuery.GetMultipleAsync("GetCrmCaseData", new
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
            crmCaseDocumentStatuses,
            crmCaseNotes,
            crmCaseStatuses,
            crmCaseStatusChanges) =
                (
                    multi.Read<CrmCaseOutputModel>().ToList(),
                    multi.Read<CRMCaseAssignedToTeamModel>().ToList(),
                    multi.Read<CRMCaseAssignedToUserModel>().ToList(),
                    multi.Read<CRMCaseDocumentModel>().ToList(),
                    multi.Read<CRMCaseDocumentStatusModel>().ToList(),
                    multi.Read<CRMCaseNoteModel>().ToList(),
                    multi.Read<CRMCaseStatusModel>().ToList(),
                    multi.Read<CRMCaseStatusChangeModel>().ToList()
                );

        foreach (var crmCase in crmCases)
        {
            crmCase.CRMCaseAssignedToTeam = crmCaseAssignedToTeams.FirstOrDefault(t => t.CRMCaseId == crmCase.Id);
            crmCase.CRMCaseAssignedToUser = crmCaseAssignedToUsers.FirstOrDefault(u => u.CRMCaseId == crmCase.Id);
            crmCase.CRMCaseDocuments = crmCaseDocuments.Where(d => d.CRMCaseId == crmCase.Id).ToList();
            //crmCase.CRMCaseDocumentStatus = crmCaseDocumentStatuses.SingleOrDefault(ds => ds. == crmCase.CRMCaseDocuments.);
            crmCase.CRMCaseNotes = crmCaseNotes.Where(n => n.CRMCaseId == crmCase.Id).ToList();
            //crmCase.CRMCaseStatus = crmCaseStatuses.SingleOrDefault(s => s.CaseStatusDescription == crmCase.Id);
            crmCase.CRMCaseStatusChanges = crmCaseStatusChanges.Where(sc => sc.CRMCaseStatusId == crmCase.CRMCaseStatusId).ToList();
        }

        return crmCases.ToList();
    }
}

