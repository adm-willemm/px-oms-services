using Mapster;
using OMS.WMS.Company.Data.Validators.Company;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class UpdateCompanyHandler : IRequestHandler<UpdateCompanyCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public UpdateCompanyHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyCommand command, CancellationToken cancellationToken)
    {
        var company = await _companyService.GetCompanyById(command.model.Id);
        if (company == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find a Company record to update!");

        var validationResult = new CreateCompanyRequestValidator().Validate(command.model);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        command.model.Created = company.Created;
        command.model.CreatedBy = company.CreatedBy;
        command.model.Modified = DateTimeOffset.Now;

        if (await _companyService.UpdateCompany(command.model.Adapt<BuildingBlocks.Domain.Entities.Company>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}