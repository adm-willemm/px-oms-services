using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using Mapster;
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
            command.CaseFilterRequest.CaseStatusIds,
            command.CaseFilterRequest.CaseTypeIds,
            command.CaseFilterRequest.Search
        });

        // Load main result set
        var (totalCases, crmCases) = ( multi.Read<int>().FirstOrDefault(),  multi.Read<CrmCaseOutputEvaluatedModel>().ToList() );

        CrmOutputPaginatedData pagedData = new()
        {
            CrmCaseData = new List<CrmCaseOutputModel>()
        };

        if (crmCases.IsNotNullOrEmpty())
        {
            foreach (var serviceCase in crmCases) 
            {
                var data = serviceCase.Adapt<CrmCaseOutputModel>();
                data.CompanyDetails = serviceCase.Adapt<CompanyDetailsModel>();
                data.ContactPersonDetails = serviceCase.Adapt<CompanyContactPersonDetailsModel>();
                pagedData.CrmCaseData.Add(data);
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

