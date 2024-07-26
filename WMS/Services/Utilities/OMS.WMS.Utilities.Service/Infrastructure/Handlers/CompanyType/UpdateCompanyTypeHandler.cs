using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCompanyTypeHandler : IRequestHandler<UpdateCompanyTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCompanyTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyTypeCommand command, CancellationToken cancellationToken)
    {
        var CompanyType = await _utilityService.GetCompanyTypeById(command.model.Id);
        if (CompanyType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Company Type record to update!");

        command.model.Created = CompanyType.Created;
        command.model.CreatedBy = CompanyType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCompanyType(command.model.Adapt<CompanyType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}