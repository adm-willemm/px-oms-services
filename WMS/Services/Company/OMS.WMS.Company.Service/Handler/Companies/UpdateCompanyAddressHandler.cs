using Azure.Core;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class UpdateCompanyAddressHandler : IRequestHandler<UpdateCompanyAddressCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public UpdateCompanyAddressHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyAddressCommand command, CancellationToken cancellationToken)
    {
        if (await _companyService.GetCompanyAddress(command.model.CompanyId, command.model.AddressId, command.model.AddressTypeId) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find a Company Address record to update!");

        if (await _companyService.UpdateCompanyAddress(command.model.Adapt<CompanyAddress>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}