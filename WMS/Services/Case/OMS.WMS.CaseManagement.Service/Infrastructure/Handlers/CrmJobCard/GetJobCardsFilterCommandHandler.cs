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
        var data = await _jobCardService.GetJobCardsAsync(query.pagination, query.Filter, cancellationToken);
        var result = data.EntityData;
        var mappedData = result.Adapt<List<JobCardOutputModel>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = mappedData,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(data.TotalCount / (double)query.pagination.PageSize)
                    });
    }
}

