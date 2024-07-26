using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateProvinceHandler : IRequestHandler<UpdateProvinceCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateProvinceHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateProvinceCommand command, CancellationToken cancellationToken)
    {
        var Province = await _utilityService.GetProvinceById(command.model.Id);
        if (Province == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Province record to update!");

        command.model.Created = Province.Created;
        command.model.CreatedBy = Province.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateProvince(command.model.Adapt<Province>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}