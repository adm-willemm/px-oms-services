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
        });

        // Load main result set
        var (totalCases,
            crmCases,
            crmDistributor,
            crmCaseAssignedToTeams,
            crmCaseAssignedToUsers,
            crmCaseDocuments,
            crmCaseNotes,
            crmCaseStatusChanges) =
                (
                    multi.Read<int>().FirstOrDefault(),
                    multi.Read<CrmCaseOutputModel>().ToList(),
                    multi.Read<DistributorDetailsModel>().ToList(),
                    multi.Read<CRMCaseAssignedToTeamModel>().ToList(),
                    multi.Read<CRMCaseAssignedToUserModel>().ToList(),
                    multi.Read<CRMCaseDocumentModel>().ToList(),
                    multi.Read<CRMCaseNoteModel>().ToList(),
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
                var newCases = crmCases.FilterToList(a => a.Id == Id);
                var singleCase = newCases.GetOne()!;

                pagedData.CrmCaseData.Add(new CrmCaseOutputModel
                {
                    // Assign properties directly from singleCase
                    Id = Id,
                    CompanyId = singleCase.CompanyId,
                    CompanyName = singleCase.CompanyName,
                    RegionId = singleCase.RegionId,
                    Created = singleCase.Created,
                    CreatedBy = singleCase.CreatedBy,
                    Location = singleCase.Location,
                    CaseStatusId = singleCase.CaseStatusId,
                    CaseStatus = singleCase.CaseStatus,
                    CaseStatusCode = singleCase.CaseStatusCode,
                    CaseStatusDescription = singleCase.CaseStatusDescription,
                    RequestTypeId = singleCase.RequestTypeId,
                    RequestType = singleCase.RequestType,
                    ServiceCaseItemId = singleCase.ServiceCaseItemId,
                    ServiceCaseItem = singleCase.ServiceCaseItem,
                    CurrentStatusId = singleCase.CurrentStatusId,
                    Description = singleCase.Description,
                    ServiceTypeId = singleCase.ServiceTypeId,
                    ServiceType = singleCase.ServiceType,
                    CaseCategoryId = singleCase.CaseCategoryId,
                    CaseCategory = singleCase.CaseCategory,
                    MTTCLS = singleCase.MTTCLS,
                    MTTRES = singleCase.MTTRES,
                    MTTRSLV = singleCase.MTTRSLV,
                    MTTVRFY = singleCase.MTTVRFY,
                    ReferenceCRMCaseId = singleCase.ReferenceCRMCaseId,
                    ReferenceNo = singleCase.ReferenceNo,

                    // Use the FilterToOne extension method
                    DistributorDetails = crmDistributor.FilterToOne(u => u.RegionId == newCases.GetOne()?.CompanyId && !u.RegionId.IsNotNullOrEmpty()),

                    CRMCaseAssignedToTeam = crmCaseAssignedToTeams.FilterToOne(u => u.CaseId == newCases.GetOne()?.Id && u.CaseId.IsNotNullOrEmpty()),
                    CRMCaseAssignedToUser = crmCaseAssignedToUsers.FilterToOne(u => u.CaseId == newCases.GetOne()?.Id && u.CaseId.IsNotNullOrEmpty()),

                    CRMCaseDocuments = crmCaseDocuments.FilterToList(d => d.CaseId == newCases.GetOne()?.Id && d.DocumentId.IsNotEmpty()),
                    CRMCaseNotes = crmCaseNotes.FilterToList(n => n.CaseId == newCases.GetOne()?.Id && n.CaseId.HasValue),
                    CRMCaseStatusChanges = crmCaseStatusChanges.FilterToList(sc => sc.CaseId == singleCase.Id)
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

