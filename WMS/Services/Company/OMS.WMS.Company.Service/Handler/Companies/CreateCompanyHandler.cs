using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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

    public async Task<OMSResponse> Handle(CreateCompanyCommand command, CancellationToken cancellationToken)
    {
        var instance = await _companyService.GetCompanyByCompanyName(command.model.TradingAs);
        if (instance != null)
            return OMSResponse.RecordExistsConflictResponse(instance.Adapt<CompanyDto>(), "Company already exists!");

        instance = await _companyService.CreateCompany(command.model.Adapt<Company>());
        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<CompanyDto>());
            
        return OMSResponse.CustomResponse(false);
    }
}