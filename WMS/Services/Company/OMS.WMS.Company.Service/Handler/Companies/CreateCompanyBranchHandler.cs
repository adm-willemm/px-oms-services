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
    public async Task<OMSResponse> Handle(CreateCompanyBranchCommand command, CancellationToken cancellationToken)
    {
        var instance = await _companyService.GetCompanyByCompanyName(command.model.TradingAs);
        if (instance != null)
            return OMSResponse.RecordExistsConflictResponse(instance.Adapt<CompanyDto>(), $"Company name already exists: {command.model.TradingAs}");

        instance = await _companyService.CreateCompany(command.model.Adapt<Company>());
        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<CompanyDto>());
        
        return OMSResponse.CustomResponse(false);
    }
}