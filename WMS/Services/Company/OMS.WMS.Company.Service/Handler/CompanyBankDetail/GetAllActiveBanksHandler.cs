
namespace OMS.WMS.Company.Service.Handler.BankDetail;

using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Query.BankDetail;

public class GetAllActiveBanksHandler : IRequestHandler<GetAllActiveBanksQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllActiveBanksHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(GetAllActiveBanksQuery query, CancellationToken token = default)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetAllActiveBanks(), "Banks record/s found!");
    }
}