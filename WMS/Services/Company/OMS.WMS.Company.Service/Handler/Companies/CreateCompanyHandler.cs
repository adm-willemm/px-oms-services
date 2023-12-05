using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Company.Data.Validators.Company;

public class CreateCompanyHandler : IRequestHandler<CreateCompanyCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyCommand command, CancellationToken cancellationToken)
    {
        var validationResult = new CreateCompanyRequestValidator().Validate(command.model);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var instance = await _companyService.CreateCompany(command.model.Adapt<Company>());
        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<CompanyDto>());
            
        return OMSResponse.CustomResponse(false);
    }
}