using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Command.Company;
using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Data.Responses.Companies;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

public class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, BaseApiResponse<CreateCompanyResponse>>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyCommandHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<BaseApiResponse<CreateCompanyResponse>> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var response = await _companyService.CreateCompany(request.CreateCompanyRequest);
        if (response.IsNull())
            return BaseApiResponse<CreateCompanyResponse>.ErrorResponse(CompanyServiceCustomMessages.CompanyNotCreated);

        return BaseApiResponse<CreateCompanyResponse>.SuccessResponse(response.Adapt<CompanyDto>().ToCreateCompanyResponse());
    }
}