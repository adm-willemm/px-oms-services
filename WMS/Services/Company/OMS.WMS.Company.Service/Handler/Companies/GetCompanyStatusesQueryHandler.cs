
namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyStatusesQueryHandler : IRequestHandler<Query.Company.GetCompanyStatusesQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetCompanyStatusesQueryHandler(ICompanyService compsvc) => _companyService = compsvc;
    public async Task<OMSResponse> Handle(Query.Company.GetCompanyStatusesQuery request, CancellationToken cancellationToken) 
        => OMSResponse.CustomExistsResponse(await _companyService.GetCompanyStatuses(), "No Company Type record/s found!");
}
