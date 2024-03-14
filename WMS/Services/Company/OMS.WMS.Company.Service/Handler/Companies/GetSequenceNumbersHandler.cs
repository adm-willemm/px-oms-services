using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetSequenceNumbersHandler : IRequestHandler<GetSequenceNumbersQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetSequenceNumbersHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }    

    public async Task<OMSResponse> Handle(GetSequenceNumbersQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetSequenceNumbers(), "No sequence number record/s found!");
    }
}
