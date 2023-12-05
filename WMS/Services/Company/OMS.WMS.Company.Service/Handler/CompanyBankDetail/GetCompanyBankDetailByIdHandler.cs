using OMS.WMS.Company.Service.Query.BankDetail;

namespace OMS.WMS.Company.Service.Handler.BankDetail;

public class GetCompanyBankDetailByIdHandler : IRequestHandler<GetCompanyBankDetailByIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetCompanyBankDetailByIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetCompanyBankDetailByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _companyService.GetCompanyBankDetailById(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}