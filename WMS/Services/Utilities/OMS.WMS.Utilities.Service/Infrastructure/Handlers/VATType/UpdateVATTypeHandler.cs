using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateVATTypeHandler : IRequestHandler<UpdateVATTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateVATTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateVATTypeCommand command, CancellationToken cancellationToken)
    {
        var VATType = await _utilityService.GetVATTypeById(command.model.Id);
        if (VATType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find VAT Type record to update!");

        command.model.Created = VATType.Created;
        command.model.CreatedBy = VATType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateVATType(command.model.Adapt<VATType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}