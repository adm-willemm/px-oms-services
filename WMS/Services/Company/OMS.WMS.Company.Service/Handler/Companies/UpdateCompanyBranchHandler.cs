using Mapster;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class UpdateCompanyBranchHandler : IRequestHandler<UpdateCompanyBranchCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public UpdateCompanyBranchHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyBranchCommand command, CancellationToken cancellationToken)
    {
        if (await _companyService.GetCompanyById(command.model.Id) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find a Company Branch record to update!");

        if (await _companyService.UpdateCompany(command.model.Adapt<BuildingBlocks.Domain.Entities.Company>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}