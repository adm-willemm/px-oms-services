using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCountryHandler : IRequestHandler<UpdateCountryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCountryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCountryCommand command, CancellationToken cancellationToken)
    {
        var Country = await _utilityService.GetCountryById(command.model.Id);
        if (Country == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Country record to update!");

        command.model.Created = Country.Created;
        command.model.CreatedBy = Country.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCountry(command.model.Adapt<Country>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}