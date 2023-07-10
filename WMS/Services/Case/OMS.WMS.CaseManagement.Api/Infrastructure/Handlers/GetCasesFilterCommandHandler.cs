using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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

        var caseIds = crmCases.Select(c => c.Id).ToHashSet();

        var crmCase = new List<CrmCaseOutputModel>();

        foreach (var Id in caseIds)
        {
            var newCases = crmCases.Where(a => a.Id == Id).ToList();

            crmCase.Add(

                    new CrmCaseOutputModel
                    {
                        Id = Id,
                        IsActive = newCases.Select(a => a.IsActive).GetOne(),
                        CompanyId = newCases.Select(a => a.CompanyId).GetOne(),
                        Created = newCases.Select(a => a.Created).GetOne(),
                        CreatedBy = newCases.Select(a => a.CreatedBy).GetOne(),
                        CRMCaseStatusId = newCases.Select(a => a.CRMCaseStatusId).GetOne(),
                        CRMRequestTypeId = newCases.Select(a => a.CRMRequestTypeId).GetOne(),
                        CRMServiceCaseItemId = newCases.Select(a => a.CRMServiceCaseItemId).GetOne(),
                        CurrentStatusId = newCases.Select(a => a.CurrentStatusId).GetOne(),
                        Description = newCases.Select(a => a.Description).GetOne(),
                        CRMServiceTypeId = newCases.Select(a => a.CRMServiceTypeId).GetOne(),
                        CRMCaseCategoryId = newCases.Select(a => a.CRMCaseCategoryId).GetOne(),
                        MTTCLS = newCases.Select(a => a.MTTCLS).GetOne(),
                        MTTRES = newCases.Select(a => a.MTTRES).GetOne(),
                        MTTRSLV = newCases.Select(a => a.MTTRSLV).GetOne(),
                        MTTVRFY = newCases.Select(a => a.MTTVRFY).GetOne(),
                        ReferenceCRMCaseId = newCases.Select(a => a.ReferenceCRMCaseId).GetOne(),
                        ReferenceNo = newCases.Select(a => a.ReferenceNo).GetOne(),

                        CRMCaseStatus = crmCaseStatuses.FirstOrDefault(s => s.CaseStatusId == newCases.Select(a => a.CRMCaseStatusId).GetOne()),
                        CRMCaseAssignedToTeam = crmCaseAssignedToTeams.Where(u => u.CRMTeamId == newCases.GetOne()?.CRMTeamId && (!u.CRMTeamId.IsEmpty())).GetOne(), 
                        CRMCaseAssignedToUser = crmCaseAssignedToUsers.Where(u => u.PersonId == newCases.GetOne()?.PersonId && (!u.PersonId.IsEmpty())).GetOne(), 

                        CRMCaseDocuments = crmCaseDocuments.Where(d => d.DocumentId == newCases.GetOne()?.DocumentId && (!d.DocumentId.IsEmpty())).ToList(),
                        CRMCaseNotes = crmCaseNotes.Where(n => n.CRMCaseId == newCases.GetOne()?.Id && (!n.CRMCaseId.IsEmpty())).ToList(),
                        CRMCaseStatusChanges = crmCaseStatusChanges.Where(sc => sc.CRMCaseStatusId == newCases.Select(a => a.CRMCaseStatusId).GetOne()).ToList()
                    });
        }

        return command.CaseFilterRequest.SortBy == "Recent"
            ? crmCase.OrderByDescending(a => a.Created).ToList()
            : crmCase.OrderBy(a => a.Created).ToList();
    }
}

