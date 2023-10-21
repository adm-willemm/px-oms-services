using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Data.Validators.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class CreateRetailerHandler : IRequestHandler<CreateRetailerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateRetailerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateRetailerCommand command, CancellationToken cancellationToken)
    {
        var validationResult = new CreateRetailerProfileRequestValidator().Validate(command.model);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var result = await _retailerService.GetRetailerById(createRetailerRequest.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<RetailerProfileDto>(), CustomResponseMessages.AlreadyExists("Retailer"));

        return OMSResponse.CustomResponse(false);
    }
}