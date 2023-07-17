using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using Mapster;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;
using System.Data;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCasesFilterCommandHandler : IRequestHandler<GetCasesFilterCommand, CrmOutputPaginatedData?>
{
    private readonly IGetQuery _getQuery;

    public GetCasesFilterCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<CrmOutputPaginatedData?> Handle(GetCasesFilterCommand command, CancellationToken cancellationToken)
    {
        var multi = await _getQuery.GetMultipleAsync(CaseQueries.GetCrmCaseByFilters, new
        {
            command.CaseFilterRequest.PageNumber,
            command.CaseFilterRequest.PageSize,
            command.CaseFilterRequest.CrmCaseStatusIds,
            command.CaseFilterRequest.CrmCaseCategoryIds,
            command.CaseFilterRequest.CrmRequestTypeIds,
            command.CaseFilterRequest.Search
        }, commandType: CommandType.StoredProcedure);

        // Load main result set
        var (totalCases, 
            crmCases,
            crmCaseAssignedToTeams,
            crmCaseAssignedToUsers,
            crmCaseDocuments,
            crmCaseNotes,
            crmCaseStatuses,
            crmCaseStatusChanges) =
                (
                    multi.Read<int>().FirstOrDefault(),
                    multi.Read<CrmCaseOutputModel>().ToList(),
                    multi.Read<CRMCaseAssignedToTeamModel>().ToList(),
                    multi.Read<CRMCaseAssignedToUserModel>().ToList(),
                    multi.Read<CRMCaseDocumentModel>().ToList(),
                    multi.Read<CRMCaseNoteModel>().ToList(),
                    multi.Read<CRMCaseStatusModel>().ToList(),
                    multi.Read<CRMCaseStatusChangeModel>().ToList()
                );

        var caseIds = crmCases.Where(c => c.Id.HasValue).Select(c => c.Id.Value).ToHashSet();

        CrmOutputPaginatedData pagedData = new()
        {
            CrmCaseData = new List<CrmCaseOutputModel>()
        };

        if (caseIds.IsNotNullOrEmpty())
        {
            foreach (var Id in caseIds)
            {
                var newCases = crmCases.Where(a => a.Id == Id).ToList();

                var singleCase = newCases.GetOne();

                pagedData.CrmCaseData.Add(

                        new CrmCaseOutputModel
                        {
                            Id = Id,
                            IsActive = singleCase.IsActive,
                            CompanyId = singleCase.CompanyId,
                            Created = singleCase.Created,
                            CreatedBy = singleCase.CreatedBy,
                            PersonId = singleCase.PersonId,
                            Location = singleCase.Location,
                            CRMCaseStatusId = singleCase.CRMCaseStatusId,
                            CRMRequestTypeId = singleCase.CRMRequestTypeId,
                            CRMServiceCaseItemId = singleCase.CRMServiceCaseItemId,
                            CurrentStatusId = singleCase.CurrentStatusId,
                            Description = singleCase.Description,
                            CRMServiceTypeId = singleCase.CRMServiceTypeId,
                            CRMCaseCategoryId = singleCase.CRMCaseCategoryId,
                            MTTCLS = singleCase.MTTCLS,
                            MTTRES = singleCase.MTTRES,
                            MTTRSLV = singleCase.MTTRSLV,
                            MTTVRFY = singleCase.MTTVRFY,
                            ReferenceCRMCaseId = singleCase.ReferenceCRMCaseId,
                            ReferenceNo = singleCase.ReferenceNo,

                            CRMCaseStatus = crmCaseStatuses.FirstOrDefault(s => s.CaseStatusId == newCases.Select(a => a.CRMCaseStatusId).GetOne()),
                            CRMCaseAssignedToTeam = crmCaseAssignedToTeams.Where(u => u.CRMTeamId == newCases.GetOne()?.CRMTeamId && (!u.CRMTeamId.IsEmpty())).GetOne(),
                            CRMCaseAssignedToUser = crmCaseAssignedToUsers.Where(u => u.PersonId == newCases.GetOne()?.PersonId && (!u.PersonId.IsEmpty())).GetOne(),

                            CRMCaseDocuments = crmCaseDocuments.Where(d => d.CaseId == newCases.GetOne()?.Id && (!d.DocumentId.IsEmpty())).ToList(),
                            CRMCaseNotes = crmCaseNotes.Where(n => n.CRMCaseId == newCases.GetOne()?.Id && (!n.CRMCaseId.IsEmpty())).ToList(),
                            CRMCaseStatusChanges = crmCaseStatusChanges.Where(sc => sc.CRMCaseStatusId == newCases.Select(a => a.CRMCaseStatusId).GetOne()).ToList()
                        });
            }

            var details = PagedList<CrmCaseOutputModel>.Create(pagedData.CrmCaseData,
                command.CaseFilterRequest.PageNumber, command.CaseFilterRequest.PageSize);

            pagedData.TotalCases = totalCases;
            pagedData.TotalPages = details.TotalPages;
            pagedData.TotalCount = details.TotalCount;
            pagedData.CurrentPage = details.CurrentPage;

            pagedData.CrmCaseData.SortByProperty(c => c.Created, descending: command.CaseFilterRequest.SortBy.ToLower() == "recent");
            
            return pagedData;
        }
        return null;
    }

}

