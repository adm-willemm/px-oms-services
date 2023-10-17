using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Company;

using BuildingBlocks.Domain.Entities;

public class CreateCompanyBranchHandler : IRequestHandler<CreateCompanyBranchCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyBranchHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(CreateCompanyBranchCommand request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyByCompanyName(request.CreateCompanyBranchRequest.TradingAs);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyDto>(), CompanyServiceCustomMessages.CompanyAlreadyExists);  

        result = await _companyService.CreateCompany(request.CreateCompanyBranchRequest.Adapt<Company>());
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyDto>());
    }
}