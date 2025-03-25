using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class UpdateRetailerProfileHandler : IRequestHandler<UpdateRetailerProfileCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateRetailerProfileHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(UpdateRetailerProfileCommand command, CancellationToken cancellationToken)
    {
        var retailer = await _retailerService.GetRetailerProfileById(command.model.CompanyId);
        if (retailer == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Retailer Profile record to update!");

        command.model.Created = retailer.Created;
        command.model.CreatedBy = retailer.CreatedBy;
        command.model.Modified = DateTimeOffset.Now;

        if (await _retailerService.UpdateRetailerProfile(command.model.Adapt<RetailerProfile>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}