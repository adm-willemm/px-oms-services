using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using System.Data;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCasesFilterCommandHandler : IRequestHandler<GetCasesFilterQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCasesFilterCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCasesFilterQuery command, CancellationToken cancellationToken)
    {
        var multi = await _getQuery.GetMultipleAsync(CaseQueryConstants.GetCrmCaseByFilters, new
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
            crmDistributor,
            crmCaseAssignedToTeams,
            crmCaseAssignedToUsers,
            crmCaseDocuments,
            crmCaseNotes,
            crmCaseStatuses,
            crmCaseStatusChanges) =
                (
                    multi.Read<int>().FirstOrDefault(),
                    multi.Read<CrmCaseOutputModel>().ToList(),
                    multi.Read<DistributorDetailsModel>().ToList(),
                    multi.Read<CRMCaseAssignedToTeamModel>().ToList(),
                    multi.Read<CRMCaseAssignedToUserModel>().ToList(),
                    multi.Read<CRMCaseDocumentModel>().ToList(),
                    multi.Read<CRMCaseNoteModel>().ToList(),
                    multi.Read<CRMCaseStatusModel>().ToList(),
                    multi.Read<CRMCaseStatusChangeModel>().ToList()
                );

        HashSet<Guid> caseIds = crmCases.Where(c => c.Id.HasValue).Select(c => c.Id!.Value).ToHashSet();

        CrmOutputPaginatedData pagedData = new()
        {
            CrmCaseData = new List<CrmCaseOutputModel>()
        };

        if (caseIds.IsNotNullOrEmpty())
        {
            foreach (var Id in caseIds)
            {
                var newCases = crmCases.Where(a => a.Id == Id).ToList();
                var singleCase = newCases.GetOne()!;

                pagedData.CrmCaseData.Add(new CrmCaseOutputModel
                {
                    // Assign properties directly from singleCase
                    Id = Id,
                    IsActive = singleCase.IsActive,
                    CompanyId = singleCase.CompanyId,
                    RegionId = singleCase.RegionId,
                    Created = singleCase.Created,
                    CreatedBy = singleCase.CreatedBy,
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

                    // Use the FilterToOne extension method
                    CRMCaseStatus = crmCaseStatuses.FilterToOne(s => s.CaseStatusId == newCases.Select(a => a.CaseStatusId).GetOne()),

                    DistributorDetails = crmDistributor.FilterToOne(u => u.RegionId == newCases.GetOne()?.CompanyId && !u.RegionId.IsNotNullOrEmpty()),

                    CRMCaseAssignedToTeam = crmCaseAssignedToTeams.FilterToOne(u => u.CRMCaseId == newCases.GetOne()?.Id && u.CRMCaseId.IsNotNullOrEmpty()),
                    CRMCaseAssignedToUser = crmCaseAssignedToUsers.FilterToOne(u => u.CRMCaseId == newCases.GetOne()?.Id && u.CRMCaseId.IsNotNullOrEmpty()),

                    CRMCaseDocuments = crmCaseDocuments.FilterToList(d => d.CRMCaseId == newCases.GetOne()?.Id && d.DocumentId.IsNotEmpty()),
                    CRMCaseNotes = crmCaseNotes.FilterToList(n => n.CRMCaseId == newCases.GetOne()?.Id && n.CRMCaseId.HasValue),
                    CRMCaseStatusChanges = crmCaseStatusChanges.FilterToList(sc => sc.CRMCaseId == singleCase.Id)
                });
            }

            var details = PagedList<CrmCaseOutputModel>.Create(pagedData.CrmCaseData,
                command.CaseFilterRequest.PageNumber, command.CaseFilterRequest.PageSize, totalCases);

            if (details.IsNull())
            {
                return OMSResponse.CustomExistsResponse(details);
            }

            pagedData.TotalPages = details.TotalPages;
            pagedData.TotalCases = details.TotalCount;
            pagedData.CurrentPage = details.CurrentPage;
            pagedData.PageSize = details.PageSize;

            pagedData.CrmCaseData.SortByProperty(c => c.Created, sortBy: command.CaseFilterRequest.SortBy);

            return OMSResponse.CustomExistsResponse(pagedData);
        }
        return OMSResponse.CustomExistsResponse(null);
    }

}

