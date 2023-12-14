using Models = BuildingBlocks.Domain.Models;
using Entities = BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Company;
public class CreateCompanyPersonHandler : IRequestHandler<CreateCompanyPersonCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyPersonHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(CreateCompanyPersonCommand command, CancellationToken cancellationToken)
    {
        var instance = await _companyService.CreateCompanyPerson(command.model.Adapt<Entities.CompanyPerson>());
        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<Models.CompanyDto>());
        
        return OMSResponse.CustomResponse(false);
    }
}