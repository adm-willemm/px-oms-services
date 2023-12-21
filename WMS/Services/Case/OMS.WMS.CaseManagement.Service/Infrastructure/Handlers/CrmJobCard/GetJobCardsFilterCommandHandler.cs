namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public class GetJobCardsCommandHandler : IRequestHandler<GetJobCardsQuery, OMSResponse>
{
    private readonly IJobCardService _jobCardService;

    public GetJobCardsCommandHandler(IJobCardService jobCardService)
    {
        _jobCardService = jobCardService;
    }

    public async Task<OMSResponse> Handle(Queries.CrmJobCard.GetJobCardsQuery query, CancellationToken cancellationToken)
    {

        var crmPaginatedData = new CrmCaseOutputPaginatedData();
        var data = await _jobCardService.GetJobCardsAsync(query.pagination, query.Filter, cancellationToken);
        var mappedData = data.EntityData.Adapt(crmPaginatedData.CrmCaseData);

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = mappedData,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(data.TotalCount / (double)query.pagination.PageSize)
                    });

        //var crmPaginatedData = new JobCardOutputPaginatedData();
        //var data = await _jobCardService.GetJobCardsByFilterAsync(query.JobCardFilterRequest);
        //var mappedData = data.EntityData.Adapt(crmPaginatedData.JobCardData);

        //JobCardOutputPaginatedData pagedData = new()
        //{
        //    TotalJobCards = data.TotalCount,
        //    JobCardData = mappedData
        //};

        //var details = PagedList<JobCardOutputModel>.Create(mappedData!, query.JobCardFilterRequest.PageNumber, query.JobCardFilterRequest.PageSize, pagedData.TotalJobCards);

        //if (details.IsNull())
        //{
        //    return OMSResponse.CustomExistsResponse(details);
        //}

        //pagedData.TotalPages = details.TotalPages;
        //pagedData.TotalJobCards = details.TotalCount;
        //pagedData.CurrentPage = details.CurrentPage;
        //pagedData.PageSize = details.PageSize;

        //pagedData.JobCardData!.SortByProperty(c => c.Created, sortBy: query.JobCardFilterRequest.SortBy);
        //return OMSResponse.CustomExistsResponse(pagedData);
    }
}

