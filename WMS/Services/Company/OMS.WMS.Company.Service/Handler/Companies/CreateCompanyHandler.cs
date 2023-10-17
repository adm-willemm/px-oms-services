using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;
using BuildingBlocks.Domain.Entities;

public class CreateCompanyHandler : IRequestHandler<CreateCompanyCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyByCompanyName(request.CreateCompanyRequest.TradingAs);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyDto>(), CompanyServiceCustomMessages.CompanyAlreadyExists);

        result = await _companyService.CreateCompany(request.CreateCompanyRequest.Adapt<Company>());
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyDto>());
    }
}