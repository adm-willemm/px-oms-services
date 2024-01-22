namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetJobCardStatusCommandHandler : IRequestHandler<GetJobCardStatusQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns;
     
    public GetJobCardStatusCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetJobCardStatusQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllJobCardStatusAsync()).Adapt<IEnumerable<JobCardStatusOutputModel>>());
    }
}


