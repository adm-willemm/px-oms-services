using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Company;

public class CreateCompanyAddressHandler : IRequestHandler<CreateCompanyAddressCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyAddressHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyAddressCommand command, CancellationToken cancellationToken)
    {
        var instance = await _companyService.GetCompanyAddress(command.model.CompanyId, command.model.AddressId, command.model.AddressTypeId);
        if (instance != null)
            return OMSResponse.RecordExistsConflictResponse(instance.Adapt<CompanyAddressDto>(), "Company Address already exists!");

        instance = await _companyService.CreateCompanyAddress(command.model.Adapt<CompanyAddress>());
        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<CompanyAddressDto>());
        
        return OMSResponse.CustomResponse(false);
    }
}