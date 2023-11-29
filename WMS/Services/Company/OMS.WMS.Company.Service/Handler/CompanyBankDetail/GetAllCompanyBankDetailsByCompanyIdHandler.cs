using OMS.WMS.Company.Service.Query.BankDetail;

namespace OMS.WMS.Company.Service.Handler.BankDetail;

public class GetAllCompanyBankDetailsByCompanyIdHandler : IRequestHandler<GetAllCompanyBankDetailsByCompanyIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllCompanyBankDetailsByCompanyIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetAllCompanyBankDetailsByCompanyIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _companyService.GetAllCompanyBankDetailsByCompanyId(query.CompanyId);
        return OMSResponse.CustomExistsResponse(data);
    }
}