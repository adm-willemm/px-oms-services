using Mapster;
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
        if (await _companyService.GetCompanyAddress(command.model.CompanyId.Value) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find a Company Address record to update!");

        if (await _companyService.UpdateCompanyAddress(command.model.Adapt<Address>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}